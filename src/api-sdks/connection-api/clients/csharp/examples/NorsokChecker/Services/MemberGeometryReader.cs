using IdeaStatiCa.ConnectionApi;

namespace NorsokChecker.Services
{
	/// <summary>
	/// Reads the members of a connection from the Connection API.
	/// </summary>
	public class MemberGeometryReader
	{
		private readonly IConnectionApiClient _client;
		private readonly Action<string> _log;

		public MemberGeometryReader(IConnectionApiClient client, Action<string> log)
		{
			_client = client;
			_log = log;
		}

		/// <summary>
		/// Read members for a connection.
		/// </summary>
		public async Task<List<MemberInfo>> ReadMembersAsync(
			Guid projectId, int connectionId,
			CancellationToken ct = default)
		{
			var members = await _client.Member.GetMembersAsync(projectId, connectionId, cancellationToken: ct);
			var result = new List<MemberInfo>();

			_log($"    Members: {members.Count}");

			foreach (var m in members)
			{
				var info = new MemberInfo
				{
					Id = m.Id,
					Name = m.Name ?? $"Member {m.Id}",
					IsContinuous = m.IsContinuous,
					CrossSectionId = m.CrossSectionId,
				};

				_log($"      [{m.Id}] {info.Name} — {(m.IsContinuous ? "chord" : "brace")}");
				result.Add(info);
			}

			return result;
		}
	}

	public class MemberInfo
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public bool IsContinuous { get; set; }
		public int? CrossSectionId { get; set; }
		/// <summary>"CHS", "I-section", "RHS", "Other"</summary>
		public string ShapeType { get; set; } = "Other";
		public double WallThickness { get; set; }
		public double Fy { get; set; }
		public string MaterialName { get; set; } = string.Empty;
		public bool IsCHS => ShapeType == "CHS";
	}
}
