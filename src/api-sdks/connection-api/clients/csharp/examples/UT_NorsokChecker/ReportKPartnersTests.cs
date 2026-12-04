using System.Text.RegularExpressions;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The K derivation lists every partner with its pair force, gap and fraction (decision C4), and the
	/// allocation is stated once in the method chapter.
	/// </summary>
	[TestFixture]
	public class ReportKPartnersTests
	{
		// A +800, B -1000, C +800 kN, all at 90 deg on one face, gaps 100 mm: f_AB = f_BC = 500 kN.
		private static JointTopology ThreeBraces() => SyntheticJoint.Build(new[]
		{
			SyntheticJoint.Chord(500, 10),
			SyntheticJoint.Brace(2, "A", 90.0, 0.0, 100, originX: -0.2),
			SyntheticJoint.Brace(3, "B", 90.0, 0.0, 100, originX: 0.0),
			SyntheticJoint.Brace(4, "C", 90.0, 0.0, 100, originX: 0.2),
		}, SyntheticJoint.Load(1, (2, 800e3), (3, -1000e3), (4, 800e3)));

		private static string Derivation(string brace)
		{
			var row = ThreeBraces().JointChecks[0].Rows.Single(r => r.Name == brace);
			return NorsokHtmlReportGenerator.GenerateDerivationPage(row, brace, "CON1", "LE1", "1", "PASS", new DisplaySettings());
		}

		[Test]
		public void ABraceWithTwoPartnersListsBothWithPairForceGapAndFraction()
		{
			string html = Derivation("B");
			var rows = Regex.Matches(html, "<tr><td><b>([AC])</b></td><td>([^<]*)</td><td>([^<]*)</td><td>([^<]*)</td></tr>")
				.Select(m => (Partner: m.Groups[1].Value, F: m.Groups[2].Value, G: m.Groups[3].Value, Frac: m.Groups[4].Value))
				.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("<th>partner</th><th>f<sub>ij</sub> [kN]</th><th>g<sub>ij</sub> [mm]</th><th>fraction of |q|</th>"));
				Assert.That(rows.Select(r => r.Partner), Is.EqualTo(new[] { "A", "C" }));
				Assert.That(rows.Select(r => r.F), Is.All.EqualTo("500.0"));
				Assert.That(rows.Select(r => r.G), Is.All.EqualTo("100.0"));
				Assert.That(rows.Select(r => r.Frac), Is.All.EqualTo("50.0 %"));
			});
		}

		[Test]
		public void ABraceWithOnePartnerListsThePairForceItUsesNotThePartnersWholeForce()
		{
			// A is balanced with B only; f_AB = 500 kN of A's 800 kN, so 62.5 %
			string html = Derivation("A");

			Assert.That(html, Does.Contain("<tr><td><b>B</b></td><td>500.0</td><td>100.0</td><td>62.5 %</td></tr>"));
		}

		[Test]
		public void TheMethodChapterStatesTheAllocation()
		{
			var (topo, results) = ReportNotesTests.Joint(60.0, withWarning: false);
			string html = NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo });

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("How K, Y and X are allocated."));
				Assert.That(html, Does.Contain("each brace force is used once"));
				Assert.That(html, Does.Contain("K<sub>bal</sub>&middot;(|q<sub>i</sub>|/&Sigma;<sub>T</sub>)"));
				Assert.That(html, Does.Not.Contain("nearest"));
			});
		}
	}
}
