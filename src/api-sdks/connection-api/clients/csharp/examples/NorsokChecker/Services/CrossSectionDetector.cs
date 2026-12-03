using IdeaStatiCa.ConnectionApi;

namespace NorsokChecker.Services
{
	/// <summary>
	/// The project's cross-sections as the Members grid shows them: tube D and t from the
	/// cross-section geometry and the steel grade from the project's materials, so the grid is
	/// filled before any check runs. The reading is <see cref="ProjectSectionReader"/>.
	/// </summary>
	public class CrossSectionDetector
	{
		private readonly IConnectionApiClient _client;
		private readonly Action<string> _log;

		public CrossSectionDetector(IConnectionApiClient client, Action<string> log)
		{
			_client = client;
			_log = log;
		}

		/// <summary>Read all cross-sections from the project and detect which are circular tubes.</summary>
		public async Task<List<DetectedCrossSection>> DetectAsync(Guid projectId, CancellationToken ct = default)
		{
			var results = new List<DetectedCrossSection>();

			try
			{
				var sections = await ProjectSectionReader.ReadAsync(_client, projectId, ct);
				_log($"    Cross-sections in project: {sections.Count}");

				foreach (var (id, s) in sections)
				{
					var css = new DetectedCrossSection
					{
						Id = id,
						Name = s.Name ?? $"Cross-section {id}",
						IsCHS = s.IsCHS && s.HasDimensions,
						ShapeType = s.IsCHS && s.HasDimensions ? "CHS" : "Other",
						Diameter = s.D ?? 0,
						Thickness = s.T ?? 0,
						MaterialName = s.MaterialName ?? "",
						Fy = s.Fy is > 0 ? s.Fy.Value / 1e6 : 0,      // Pa -> MPa
						MaterialNote = s.MaterialNote,
					};
					results.Add(css);
					string shapeStr = css.IsCHS
						? $"CHS D={css.Diameter:F1}mm t={css.Thickness:F1}mm"
						: s.RejectReason(css.Name) ?? css.ShapeType;
					_log($"      [{css.Name}] → {shapeStr}"
						+ (s.MaterialNote != null ? $" — {s.MaterialNote}" : ""));
				}
			}
			catch (OperationCanceledException) { throw; }
			catch (Exception ex)
			{
				_log($"    WARNING: Could not read cross-sections: {ex.Message}");
			}

			return results;
		}
	}

	public class DetectedCrossSection
	{
		/// <summary>
		/// The cross-section's own id, so a member can be matched to ITS section via
		/// ConMember.CrossSectionId. Without this the caller had nothing to match on and fell back
		/// to sorting the project's sections by diameter, which assigned the wrong profile to every
		/// member but one.
		/// </summary>
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		/// <summary>"CHS" for a circular tube, otherwise "Other".</summary>
		public string ShapeType { get; set; } = "Other";
		public bool IsCHS { get; set; }
		/// <summary>CHS: outside diameter [mm]. 0 when not a tube.</summary>
		public double Diameter { get; set; }
		/// <summary>CHS: wall thickness [mm]. 0 when not a tube.</summary>
		public double Thickness { get; set; }
		/// <summary>Steel grade name, e.g. "S 355" — available without a calculation.</summary>
		public string MaterialName { get; set; } = string.Empty;
		/// <summary>Yield strength [MPa], fy40 band applied for a wall over 40 mm. 0 when unknown.</summary>
		public double Fy { get; set; }
		/// <summary>Why <see cref="Fy"/> is 0, when it is.</summary>
		public string? MaterialNote { get; set; }
	}
}
