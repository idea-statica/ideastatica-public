using IdeaStatiCa.Api.Connection.Model.Material;

namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// What the evaluated geometry of a cross-section says about it: the tube's D and T in mm, or
	/// the reason it is not a circular tube.
	/// </summary>
	public sealed record TubeReading(double? DMm, double? TMm, string? WhyNot)
	{
		public bool IsTube => DMm.HasValue;
	}

	/// <summary>
	/// Tube D and T from the cross-section geometry of the Connection API
	/// (<c>materials/cross-sections/{cssId}/geometry</c>): the exact line/arc outline in metres.
	///
	/// A tube is ONE component whose outline and single opening are each one full circle, and the
	/// two circles are concentric. D is the outline's diameter and T the difference of the radii.
	/// Anything else (oval, solid bar, RHS/SHS, polygon, open or built-up section) is not a tube
	/// and comes back with a reason; neither the section's name nor its type is read.
	///
	/// A circle is recognised from its arcs: every arc must lie on the circle fitted through the
	/// first one. An oval is built from arcs of different radii, so it fails that test.
	/// </summary>
	public static class TubeFromGeometry
	{
		/// <summary>Metres: two circles closer than this are the same circle (1 micrometre).</summary>
		private const double Tolerance = 1e-6;

		public static TubeReading Read(ConCrossSectionGeometry? geometry)
		{
			var comps = geometry?.Components;
			if (comps == null || comps.Count == 0)
				return Not("the geometry has no component");
			if (comps.Count != 1)
				return Not($"it has {comps.Count} components, a tube is one");

			var c = comps[0];
			var (outer, outerWhy) = ToCircle(c.Outline, "outline");
			if (outer == null)
				return Not(outerWhy!);

			var openings = c.Openings;
			int n = openings?.Count ?? 0;
			if (n == 0)
				return Not("it has no opening, so it is solid");
			if (n != 1)
				return Not($"it has {n} openings, a tube has one");

			var (inner, innerWhy) = ToCircle(openings![0], "opening");
			if (inner == null)
				return Not(innerWhy!);

			if (Math.Abs(inner.Y - outer.Y) > Tolerance || Math.Abs(inner.Z - outer.Z) > Tolerance)
				return Not("the opening is not concentric with the outline");
			if (inner.R >= outer.R)
				return Not("the opening is not inside the outline");

			return new TubeReading(2 * outer.R * 1000.0, (outer.R - inner.R) * 1000.0, null);
		}

		private static TubeReading Not(string why) => new(null, null, why);

		private sealed record Circle(double Y, double Z, double R);

		private static (Circle? Circle, string? Why) ToCircle(List<ConCssSegment>? chain, string what)
		{
			if (chain == null || chain.Count == 0)
				return (null, $"its {what} is empty");
			if (chain.Any(s => s is not ConCssArcSegment))
				return (null, $"its {what} has straight segments, so it is not a circle");

			Circle? first = null;
			foreach (ConCssArcSegment arc in chain)
			{
				var fit = Through(arc.Start, arc.Mid, arc.End);
				if (fit == null)
					return (null, $"its {what} has an arc that is not on a circle");
				first ??= fit;
				if (Math.Abs(fit.Y - first.Y) > Tolerance || Math.Abs(fit.Z - first.Z) > Tolerance
					|| Math.Abs(fit.R - first.R) > Tolerance)
					return (null, $"its {what} is not one circle (an oval, for example)");
			}
			return (first, null);
		}

		/// <summary>The circle through three points of the section plane, or null when they are collinear or missing.</summary>
		private static Circle? Through(ConCssPoint2D? p1, ConCssPoint2D? p2, ConCssPoint2D? p3)
		{
			if (p1 == null || p2 == null || p3 == null) return null;
			double ay = p1.Y, az = p1.Z, by = p2.Y, bz = p2.Z, cy = p3.Y, cz = p3.Z;
			double d = 2 * (ay * (bz - cz) + by * (cz - az) + cy * (az - bz));
			if (Math.Abs(d) < 1e-15) return null;
			double a2 = ay * ay + az * az, b2 = by * by + bz * bz, c2 = cy * cy + cz * cz;
			double uy = (a2 * (bz - cz) + b2 * (cz - az) + c2 * (az - bz)) / d;
			double uz = (a2 * (cy - by) + b2 * (ay - cy) + c2 * (by - ay)) / d;
			return new Circle(uy, uz, Math.Sqrt((ay - uy) * (ay - uy) + (az - uz) * (az - uz)));
		}
	}
}
