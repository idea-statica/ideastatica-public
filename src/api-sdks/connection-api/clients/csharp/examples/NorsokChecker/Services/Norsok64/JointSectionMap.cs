using IdeaStatiCa.Api.Connection.Model.Material;

namespace NorsokChecker.Services.Norsok64
{
	/// <summary>One cross-section of the project with what was read for it: its geometry, or why that failed.</summary>
	public sealed record SectionSource(
		ConCrossSection Section, ConCrossSectionGeometry? Geometry, string? GeometryError = null);

	/// <summary>
	/// Builds {crossSectionId -> JointSectionInfo} from the Material API: D/T from the cross-section
	/// geometry (see <see cref="TubeFromGeometry"/>), f_y/f_u from the project's steel material that
	/// the section's MaterialName names. Neither the section's name nor its type is parsed, and a
	/// material that cannot be found stays unknown — there is no default.
	/// </summary>
	public static class JointSectionMap
	{
		/// <summary>A wall over this [mm] takes fy40/fu40 where the material has them.</summary>
		private const double ThickWallMm = 40.0;

		/// <param name="steelMaterials">The project's steel materials as the API returns them (IOM material elements).</param>
		/// <param name="steelError">Why the steel materials could not be read, when they could not.</param>
		public static Dictionary<int, JointSectionInfo> FromCrossSections(
			IEnumerable<SectionSource> sections, IEnumerable<object> steelMaterials, string? steelError = null)
		{
			var steel = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (var m in steelMaterials)
				if (m is IdeaRS.OpenModel.Material.Material { Name: { Length: > 0 } n })
					steel.TryAdd(n.Trim(), m);

			var map = new Dictionary<int, JointSectionInfo>();
			foreach (var src in sections)
			{
				var cs = src.Section;
				var info = new JointSectionInfo { Name = cs.Name };

				if (src.Geometry == null)
				{
					info.TypeName = "of unknown shape (its geometry could not be read"
						+ (string.IsNullOrEmpty(src.GeometryError) ? ")" : $": {src.GeometryError})");
				}
				else
				{
					var tube = TubeFromGeometry.Read(src.Geometry);
					info.IsCHS = tube.IsTube;
					info.D = tube.DMm;
					info.T = tube.TMm;
					if (!tube.IsTube) info.TypeName = $"not a circular tube ({tube.WhyNot})";
				}

				string? matName = cs.Definition switch
				{
					ConCrossSectionLibraryDefinition lib => lib.MaterialName,
					ConCrossSectionParametricDefinition par => par.MaterialName,
					_ => null,
				};
				if (string.IsNullOrWhiteSpace(matName))
					matName = src.Geometry?.Components?.FirstOrDefault()?.MaterialName;
				info.MaterialName = matName;

				if (string.IsNullOrWhiteSpace(matName))
					info.MaterialNote = "the section names no material";
				else if (steelError != null)
					info.MaterialNote = $"the steel materials of the project could not be read ({steelError})";
				else if (!steel.TryGetValue(matName!.Trim(), out var el))
					info.MaterialNote = $"material '{matName}' is not among the steel materials of the project";
				else
				{
					bool thick = info.T is > ThickWallMm;
					double? fy40 = thick ? GetDouble(el, "fy40") : null;
					double? fu40 = thick ? GetDouble(el, "fu40") : null;
					info.Fy = fy40 ?? GetDouble(el, "fy");
					info.Fu = fu40 ?? GetDouble(el, "fu");
					if (info.Fy == null)
						info.MaterialNote = $"material '{matName}' has no yield strength";
				}

				map[cs.Id] = info;
			}
			return map;
		}

		/// <summary>Read a double property by name (the steel material subclasses differ per code).</summary>
		private static double? GetDouble(object obj, string prop)
		{
			var p = obj.GetType().GetProperty(prop);
			if (p == null || p.PropertyType != typeof(double)) return null;
			double v = (double)p.GetValue(obj)!;
			return v > 0 ? v : null;
		}
	}
}
