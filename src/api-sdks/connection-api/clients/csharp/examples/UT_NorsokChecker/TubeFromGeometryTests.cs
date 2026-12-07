using IdeaStatiCa.Api.Connection.Model.Material;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Tube D and T from the evaluated cross-section geometry of the Connection API.
	///
	/// The geometry here is built from the diameter and wall the section is catalogued with, as four
	/// quarter arcs per circle, which is how the service returns a circle. The expected D/T are the
	/// values of the five tubes of gate_coverage.ideaCon measured on services 26.1.0.5973, 26.1.1.2809 and
	/// 26.1.2.3610 (norsok-26.1-precheck), not values computed by this code.
	/// </summary>
	[TestFixture]
	public class TubeFromGeometryTests
	{
		internal static ConCssPoint2D P(double cy, double cz, double r, double deg) => new()
		{
			Y = cy + r * Math.Cos(deg * Math.PI / 180), Z = cz + r * Math.Sin(deg * Math.PI / 180),
		};

		internal static ConCssArcSegment Arc(double cy, double cz, double r, double a0, double a1) => new()
		{
			Start = P(cy, cz, r, a0), Mid = P(cy, cz, r, (a0 + a1) / 2), End = P(cy, cz, r, a1),
		};

		internal static List<ConCssSegment> Circle(double r, double cy = 0, double cz = 0)
		{
			var chain = new List<ConCssSegment>();
			for (int k = 0; k < 4; k++) chain.Add(Arc(cy, cz, r, k * 90, (k + 1) * 90));
			return chain;
		}

		/// <summary>An oval is built of arcs of two different radii: two of <paramref name="big"/> and two of <paramref name="small"/>.</summary>
		internal static List<ConCssSegment> Oval(double big, double small) => new()
		{
			Arc(0, -(big - small), big, 60, 120),
			Arc(big - small, 0, small, 150, 210),
			Arc(0, big - small, big, 240, 300),
			Arc(-(big - small), 0, small, -30, 30),
		};

		internal static List<ConCssSegment> Line(double y0, double z0, double y1, double z1) => new()
		{
			new ConCssLineSegment { Start = new ConCssPoint2D { Y = y0, Z = z0 }, End = new ConCssPoint2D { Y = y1, Z = z1 } },
		};

		internal static ConCrossSectionGeometry Geo(params ConCrossSectionGeometryComponent[] comps) =>
			new() { Components = comps.ToList() };

		internal static ConCrossSectionGeometryComponent Comp(List<ConCssSegment> outline,
			params List<ConCssSegment>[] openings) => new()
		{
			Outline = outline, Openings = openings.ToList(), MaterialName = "S 355",
		};

		internal static ConCrossSectionGeometry Tube(double dMm, double tMm, double cy = 0, double cz = 0) =>
			Geo(Comp(Circle(dMm / 2000, cy, cz), Circle((dMm - 2 * tMm) / 2000, cy, cz)));

		[TestCase("PIPE127STD", 141.0, 6.5)]
		[TestCase("76.0x3.5", 76.0, 3.5)]
		[TestCase("PIPE(Imp)3-1/2XS", 102.0, 8.3)]
		[TestCase("GB-SSP42X2.5", 42.0, 2.5)]
		[TestCase("CHS30,3", 30.0, 3.0)]
		[TestCase("CHS500/20", 500.0, 20.0)]
		[TestCase("CHS300/10", 300.0, 10.0)]
		[TestCase("CHS141.3/6.55", 141.3, 6.55)]
		public void ATube_ReadsItsDiameterAndWall(string section, double dMm, double tMm)
		{
			var r = TubeFromGeometry.Read(Tube(dMm, tMm));

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.True, section);
				Assert.That(r.WhyNot, Is.Null);
				Assert.That(r.DMm, Is.EqualTo(dMm).Within(0.001), $"D of {section}");
				Assert.That(r.TMm, Is.EqualTo(tMm).Within(0.001), $"T of {section}");
			});
		}

		[Test]
		public void ATubeOffTheOrigin_IsStillATube()
		{
			var r = TubeFromGeometry.Read(Tube(141.0, 6.5, cy: 0.013, cz: -0.027));

			Assert.Multiple(() =>
			{
				Assert.That(r.DMm, Is.EqualTo(141.0).Within(0.001));
				Assert.That(r.TMm, Is.EqualTo(6.5).Within(0.001));
			});
		}

		/// <summary>An oval cannot be built through the API, so it is built here: two radii.</summary>
		[Test]
		public void AnOvalOutline_IsNotATube()
		{
			var oval = Geo(Comp(Oval(0.15, 0.05), Circle(0.03)));

			var r = TubeFromGeometry.Read(oval);

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.False);
				Assert.That(r.DMm, Is.Null);
				Assert.That(r.WhyNot, Does.Contain("outline is not one circle"));
			});
		}

		[Test]
		public void AnOvalOpening_IsNotATube()
		{
			var r = TubeFromGeometry.Read(Geo(Comp(Circle(0.1), Oval(0.06, 0.03))));

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.False);
				Assert.That(r.WhyNot, Does.Contain("opening is not one circle"));
			});
		}

		[Test]
		public void ACircleOfThreeArcsOnTwoCircles_IsNotATube()
		{
			var outline = new List<ConCssSegment>
			{
				Arc(0, 0, 0.1, 0, 120), Arc(0, 0, 0.1, 120, 240), Arc(0.001, 0, 0.1, 240, 360),
			};

			Assert.That(TubeFromGeometry.Read(Geo(Comp(outline, Circle(0.08)))).IsTube, Is.False);
		}

		[Test]
		public void AnOpeningOffCentre_IsNotATube()
		{
			var r = TubeFromGeometry.Read(Geo(Comp(Circle(0.1), Circle(0.08, cy: 0.005))));

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.False);
				Assert.That(r.WhyNot, Does.Contain("not concentric"));
			});
		}

		[Test]
		public void AnOpeningLargerThanTheOutline_IsNotATube()
		{
			var r = TubeFromGeometry.Read(Geo(Comp(Circle(0.05), Circle(0.08))));

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.False);
				Assert.That(r.WhyNot, Does.Contain("not inside"));
			});
		}

		[Test]
		public void NoGeometry_IsNotATube()
		{
			Assert.Multiple(() =>
			{
				Assert.That(TubeFromGeometry.Read(null).IsTube, Is.False);
				Assert.That(TubeFromGeometry.Read(new ConCrossSectionGeometry { Components = new() }).IsTube, Is.False);
			});
		}

		/// <summary>
		/// The shapes the pre-check rejected on all three builds, rebuilt from what it recorded for
		/// each: the number of components, the openings of each, and whether the outline holds
		/// straight segments. Every one must come back with a reason; the two tubes must not.
		/// </summary>
		private static ConCrossSectionGeometryComponent Straight(int openings, bool withArcs)
		{
			var outline = Line(-0.05, -0.05, 0.05, -0.05);
			outline.AddRange(Line(0.05, -0.05, 0.05, 0.05));
			if (withArcs) outline.Add(Arc(0.04, 0.04, 0.01, 0, 90));
			var ops = Enumerable.Range(0, openings).Select(_ => Line(-0.04, -0.04, 0.04, -0.04)).ToArray();
			return Comp(outline, ops);
		}

		[TestCase("SteelCircle", 1, 0, "no opening")]
		[TestCase("RolledRhsPar", 1, 1, "straight segments")]
		[TestCase("CFRegPolygon", 1, 1, "straight segments")]
		[TestCase("CFRhs", 1, 1, "straight segments")]
		[TestCase("CFL", 1, 0, "straight segments")]
		[TestCase("RolledIPar", 1, 0, "straight segments")]
		[TestCase("RHS CF 100x50x3", 1, 1, "straight segments")]
		[TestCase("SHS CF 100x100x3,2", 1, 1, "straight segments")]
		[TestCase("HEB100", 1, 0, "straight segments")]
		[TestCase("CF2Co", 2, 0, "2 components")]
		[TestCase("Iw", 3, 0, "3 components")]
		[TestCase("BoxFl", 4, 0, "4 components")]
		public void TheShapesThePrecheckRejected_AreRejectedWithAReason(
			string shape, int components, int openings, string reason)
		{
			ConCrossSectionGeometryComponent[] comps = shape == "SteelCircle"
				? new[] { Comp(Circle(0.05)) }
				: Enumerable.Range(0, components).Select(_ => Straight(openings, withArcs: components == 1)).ToArray();

			var r = TubeFromGeometry.Read(Geo(comps));

			Assert.Multiple(() =>
			{
				Assert.That(r.IsTube, Is.False, shape);
				Assert.That(r.WhyNot, Does.Contain(reason), shape);
			});
		}

		[Test]
		public void ASectionWithTwoOpenings_IsNotATube()
		{
			var r = TubeFromGeometry.Read(Geo(Comp(Circle(0.1), Circle(0.03, cy: 0.04), Circle(0.03, cy: -0.04))));

			Assert.That(r.WhyNot, Does.Contain("2 openings"));
		}
	}
}
