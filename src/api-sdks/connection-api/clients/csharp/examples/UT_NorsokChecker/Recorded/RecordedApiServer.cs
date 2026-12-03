using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json.Linq;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// Serves the responses recorded by record_api.py (TestData/recorded/&lt;model&gt;) over HTTP on a
	/// free local port, so the REAL 26.1 client and the app's own reading code run against it and
	/// deserialize exactly what the service answered. No IDEA service is involved.
	///
	/// A request the recording does not hold is answered 404 and listed in <see cref="Misses"/>:
	/// a test then fails on a call the app makes that nobody recorded, rather than on a silent gap.
	/// </summary>
	internal sealed class RecordedApiServer : IDisposable
	{
		private const string ProjectsPrefix = "/api/5/projects/";

		private readonly HttpListener _listener = new();
		private readonly Dictionary<string, string> _bodyByEndpoint = new();
		private readonly List<string> _requests = new();
		private readonly List<string> _misses = new();
		private readonly object _gate = new();

		public string Model { get; }
		public string ServiceVersion { get; }
		public string RecordedOn { get; }
		public string BaseUrl { get; }
		public Guid ProjectId { get; } = Guid.NewGuid();

		public IReadOnlyList<string> Requests { get { lock (_gate) return _requests.ToArray(); } }
		public IReadOnlyList<string> Misses { get { lock (_gate) return _misses.ToArray(); } }

		public static string RecordedDir(string model) =>
			Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "recorded", model);

		public RecordedApiServer(string model)
		{
			Model = model;
			string dir = RecordedDir(model);
			var manifest = JObject.Parse(File.ReadAllText(Path.Combine(dir, "manifest.json")));
			ServiceVersion = (string)manifest["serviceVersion"]!;
			RecordedOn = (string)manifest["recorded"]!;
			foreach (var e in (JArray)manifest["entries"]!)
			{
				string endpoint = (string)e["endpoint"]!;
				if (!endpoint.StartsWith("GET ")) throw new InvalidDataException($"{model}: only GET is recorded, found {endpoint}");
				_bodyByEndpoint[endpoint.Substring(4)] = File.ReadAllText(Path.Combine(dir, (string)e["file"]!));
			}

			int port = FreePort();
			BaseUrl = $"http://localhost:{port}";
			_listener.Prefixes.Add(BaseUrl + "/");
			_listener.Start();
			_ = Task.Run(Serve);
		}

		private static int FreePort()
		{
			var probe = new TcpListener(IPAddress.Loopback, 0);
			probe.Start();
			int port = ((IPEndPoint)probe.LocalEndpoint).Port;
			probe.Stop();
			return port;
		}

		private async Task Serve()
		{
			while (_listener.IsListening)
			{
				HttpListenerContext ctx;
				try { ctx = await _listener.GetContextAsync(); }
				catch (Exception) { return; }
				Answer(ctx);
			}
		}

		private void Answer(HttpListenerContext ctx)
		{
			string path = ctx.Request.Url!.AbsolutePath;
			string query = ctx.Request.Url.Query.TrimStart('?');
			string full = path + (query.Length > 0 ? "?" + query : "");
			lock (_gate) _requests.Add(ctx.Request.HttpMethod + " " + full);

			int status = 200;
			string contentType = "application/json; charset=utf-8";
			string body;

			if (path.EndsWith("/api/5/clients/idea-service-version"))
				body = JValue.CreateString(ServiceVersion).ToString(Newtonsoft.Json.Formatting.None);
			else if (path.EndsWith("/api/5/clients/connect-client"))
				(body, contentType) = (Guid.NewGuid().ToString(), "text/plain; charset=utf-8");
			else if (ctx.Request.HttpMethod == "GET" && TryRecorded(path, query, out string? recorded))
				body = recorded!;
			else
			{
				lock (_gate) _misses.Add(ctx.Request.HttpMethod + " " + full);
				(status, body) = (404, "{\"message\":\"not recorded\"}");
			}

			byte[] bytes = Encoding.UTF8.GetBytes(body);
			ctx.Response.StatusCode = status;
			ctx.Response.ContentType = contentType;
			ctx.Response.ContentLength64 = bytes.Length;
			ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
			ctx.Response.Close();
		}

		private bool TryRecorded(string path, string query, out string? body)
		{
			body = null;
			if (!path.StartsWith(ProjectsPrefix)) return false;
			string rest = path.Substring(ProjectsPrefix.Length);
			int slash = rest.IndexOf('/');
			if (slash < 0 || !Guid.TryParse(rest.Substring(0, slash), out var id) || id != ProjectId) return false;
			string key = "/api/5/projects/{projectId}" + rest.Substring(slash) + (query.Length > 0 ? "?" + query : "");
			return _bodyByEndpoint.TryGetValue(key, out body);
		}

		public void Dispose()
		{
			try { _listener.Stop(); _listener.Close(); } catch (Exception) { }
		}
	}
}
