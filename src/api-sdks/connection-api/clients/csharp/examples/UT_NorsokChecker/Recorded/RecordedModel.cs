using IdeaStatiCa.Api.Connection.Model;
using IdeaStatiCa.ConnectionApi;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// One benchmark model replayed from its recording: the app's own reading code
	/// (<see cref="ProjectSectionReader"/>, Member.GetMembersAsync, LoadEffect.GetLoadEffectsAsync with
	/// isPercentage: false, <see cref="JointMemberData.FromConMember"/>) run through the real client
	/// against <see cref="RecordedApiServer"/>, so the joint input is built the way MainWindow.Run and
	/// Chapter64 build it.
	/// </summary>
	internal sealed class RecordedModel : IDisposable
	{
		public const string K = "K_CONNECTION";
		public const string X = "X_CONNECTION";
		public const string TY = "TY_CONNECTION";
		public const string TYUnitTest = "TY_CONNECTION_UNIT_TEST";
		public static readonly string[] All = { K, X, TY, TYUnitTest };

		/// <summary>quick_test.ideaCon: one chord and one brace at 45 deg on top, chord loaded with a bending moment (load effect 2).</summary>
		public const string QuickTest = "QUICK_TEST";

		/// <summary>The same model twice, the loads stored as percentages (loadsInPercentage = true) and as absolute values.</summary>
		public const string PctLoads = "PCT_LOADS", AbsLoads = "ABS_LOADS";

		private readonly RecordedApiServer _server;
		private readonly IConnectionApiClient _client;

		public string Name => _server.Model;
		public RecordedApiServer Server => _server;
		public Guid ProjectId => _server.ProjectId;
		public IReadOnlyList<ConConnection> Connections { get; }
		public Dictionary<int, JointSectionInfo> SectionMap { get; }

		private RecordedModel(RecordedApiServer server, IConnectionApiClient client,
			IReadOnlyList<ConConnection> connections, Dictionary<int, JointSectionInfo> sectionMap)
		{
			_server = server;
			_client = client;
			Connections = connections;
			SectionMap = sectionMap;
		}

		public static async Task<RecordedModel> OpenAsync(string model)
		{
			var server = new RecordedApiServer(model);
			try
			{
				var client = await new ConnectionApiServiceAttacher(server.BaseUrl).CreateApiClient();
				var connections = await client.Connection.GetConnectionsAsync(server.ProjectId);
				var sections = await ProjectSectionReader.ReadAsync(client, server.ProjectId);
				return new RecordedModel(server, client, connections, sections);
			}
			catch
			{
				server.Dispose();
				throw;
			}
		}

		public async Task<List<JointMemberData>> ReadMembersAsync(int connectionId)
		{
			var conMembers = await _client.Member.GetMembersAsync(ProjectId, connectionId);
			return conMembers
				.Select(m => JointMemberData.FromConMember(
					m, SectionMap.GetValueOrDefault(m.CrossSectionId ?? -1) ?? new JointSectionInfo()))
				.ToList();
		}

		public async Task<RecordedJoint> ReadJointAsync(int connectionId)
		{
			var members = await ReadMembersAsync(connectionId);
			var loadEffects = await _client.LoadEffect.GetLoadEffectsAsync(ProjectId, connectionId, isPercentage: false);
			var settings = await _client.LoadEffect.GetLoadSettingsAsync(ProjectId, connectionId);
			return new RecordedJoint(connectionId, Connections.First(c => c.Id == connectionId).Name ?? "",
				members, loadEffects, settings.LoadsInEquilibrium);
		}

		public void Dispose()
		{
			(_client as IDisposable)?.Dispose();
			_server.Dispose();
		}
	}

	/// <summary>The joint input of one connection as the app builds it, plus what the model says about its loads.</summary>
	internal sealed record RecordedJoint(
		int ConnectionId, string ConnectionName, List<JointMemberData> Members,
		List<ConLoadEffect> AllLoadEffects, bool LoadsInEquilibrium)
	{
		public List<ConLoadEffect> ActiveLoadEffects => AllLoadEffects.Where(le => le.Active).ToList();

		public JointTopology BuildTopology() => new JointTopologyBuilder().Build(Members, ActiveLoadEffects);
	}
}
