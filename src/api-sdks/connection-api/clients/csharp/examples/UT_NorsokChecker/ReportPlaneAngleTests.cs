using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The coplanarity column is the angle between brace planes (decision F4), not an "off-plane"
	/// deviation from a fitted plane, and the page says where the gate (15 deg) and the warning (5 deg) sit.
	/// </summary>
	[TestFixture]
	public class ReportPlaneAngleTests
	{
		private static string Page(double psiB)
		{
			var members = new List<JointMemberData>
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 45.0, 0.0, 150, lean: 1),
				SyntheticJoint.Brace(3, "B", 45.0, psiB, 150, lean: -1),
			};
			var loads = new List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect>
			{
				SyntheticJoint.Load(1, (2, 100e3), (3, -100e3)),
			};
			var results = new List<NorsokFormulaResult>();
			JointTopology? topo = null;
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(members, loads, results, 0.0, t => topo = t);
			return NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo! });
		}

		[Test]
		public void TheGeometryTableAndTheJointBlockSayAngleBetweenBracePlanes()
		{
			string html = Page(10.0);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("largest angle to another brace plane [&deg;]"));
				Assert.That(html, Does.Contain("<th colspan='2'>checks (not inputs to the resistance)</th>"));
				Assert.That(html, Does.Contain("widest angle between brace planes"));
				Assert.That(html, Does.Contain("10.0&deg; <span class='deriv-hint'>(A &ndash; B; planes through the chord axis; "
					+ "&sect;6.4.2 allows &plusmn;15&deg; &mdash; above that the joint is not assessed; the tool warns above 5&deg;)"));
				Assert.That(html, Does.Not.Contain("off-plane"));
				Assert.That(html, Does.Not.Contain("off-plane deviation"));
				Assert.That(html, Does.Contain("<i>angle between brace planes</i>"));
			});
		}

		[Test]
		public void TheCountSentenceUsesTheSameAngleAndNamesBothThresholds()
		{
			string coplanar = Page(0.0);
			string tilted = Page(10.0);

			Assert.Multiple(() =>
			{
				Assert.That(coplanar, Does.Contain("<b>2 of 2</b> braces have a plane within 0.1&deg; of every other brace plane"));
				Assert.That(tilted, Does.Contain("<b>0 of 2</b> braces have a plane within 0.1&deg; of every other brace plane"));
				Assert.That(tilted, Does.Contain("the gate is 15&deg;, above which the joint is not assessed, and the tool warns above 5&deg;"));
				Assert.That(tilted, Does.Not.Contain("lie in the fitted plane"));
			});
		}
	}
}
