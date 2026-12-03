using IdeaStatiCa.ConnectionApi;
using NorsokChecker.Services.Norsok64;

namespace NorsokChecker.Services
{
	/// <summary>
	/// Reads the project's cross-sections from the Connection API (v5) and turns them into
	/// <see cref="JointSectionInfo"/>: the section list, one geometry request per section, and the
	/// steel materials. The interpretation is <see cref="JointSectionMap"/>, which needs no service.
	/// </summary>
	public static class ProjectSectionReader
	{
		public static async Task<Dictionary<int, JointSectionInfo>> ReadAsync(
			IConnectionApiClient client, Guid projectId, CancellationToken ct = default)
		{
			var sections = await client.Material.GetCrossSectionsAsync(projectId, cancellationToken: ct);

			var sources = new List<SectionSource>();
			foreach (var cs in sections)
			{
				try
				{
					var geometry = await client.Material.GetCrossSectionGeometryAsync(projectId, cs.Id, cancellationToken: ct);
					sources.Add(new SectionSource(cs, geometry));
				}
				catch (OperationCanceledException) { throw; }
				catch (Exception ex)
				{
					sources.Add(new SectionSource(cs, null, ex.Message));
				}
			}

			List<object> steel = new();
			string? steelError = null;
			try
			{
				steel = await client.Material.GetSteelMaterialsAsync(projectId, cancellationToken: ct);
			}
			catch (OperationCanceledException) { throw; }
			catch (Exception ex)
			{
				steelError = ex.Message;
			}

			return JointSectionMap.FromCrossSections(sources, steel, steelError);
		}
	}
}
