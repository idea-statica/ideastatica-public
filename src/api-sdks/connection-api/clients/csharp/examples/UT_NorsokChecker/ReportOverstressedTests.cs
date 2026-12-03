using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// A chord-overstressed row says WHY (the engine's reason with the Q_f value) wherever it is shown,
	/// and a utilisation of +infinity reads "&gt; 999 %", never a number.
	/// </summary>
	[TestFixture]
	public class ReportOverstressedTests
	{
		private const string Reason = "chord overstressed (Q_f &lt;= 0): Q_f = -0.59";

		private static JointCheckRow Row()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
				sigmaASdMpa: -320, sigmaMySdMpa: 330, sigmaMzSdMpa: 250);
			var res = Norsok64Engine.CheckJoint(inp);
			return new JointCheckRow
			{
				Name = "M1", Engine = res, Inputs = inp,
				Classification = new KyxClass { Name = "M1", FrY = 1.0, NSd = -200e3, MipSd = 10e3, MopSd = 5e3 },
				DomClass = "Y", Util = res.UtilWeighted, Passed = res.Passed,
				NRdWeighted = res.NRdWeighted, MRdIp = res.MRdIp, MRdOp = res.MRdOp,
				WithinRange = res.WithinRange, ChordOverstressed = res.ChordOverstressed,
			};
		}

		private static string Page() => NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
			new List<(string, List<NorsokFormulaResult>)>
			{
				("CON1", new List<NorsokFormulaResult> { Joint64ReportAdapter.BuildResultFromRow(Row(), "LE2") }),
			}, expandAll: true);

		[Test]
		public void TheCardTitleAndTheDerivationNameTheReasonAndTheQfValue()
		{
			var row = Row();
			string html = Page();

			Assert.Multiple(() =>
			{
				Assert.That(row.Util, Is.EqualTo(double.PositiveInfinity), "rig: the row is overstressed");
				Assert.That(html, Does.Contain("class='card-title'>Tubular Joint &#8212; M1")
					.Or.Contain("Tubular Joint — M1"));
				Assert.That(html, Does.Contain(" — " + Reason).Or.Contain(" &#8212; " + Reason), "card title");
				Assert.That(html, Does.Contain("<p class='deriv-warn'>&#9940; chord overstressed (Q<sub>f</sub> &le; 0): Q<sub>f</sub> = -0.59."));
				Assert.That(html, Does.Not.Contain("CHORD OVERSTRESSED"));
			});
		}

		[Test]
		public void AnInfiniteUtilisationReadsOverNineNineNinePercentEverywhere()
		{
			string html = Page();

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("<span class='util-badge fail'>&gt; 999\u00a0%</span>"));
				Assert.That(html, Does.Contain("Utilisation: <strong>&gt; 999\u00a0%</strong> (&gt; 1.0, chord overstressed)"));
				Assert.That(html, Does.Contain(@"> 999\%"));
				Assert.That(html, Does.Not.Contain("99900.0"));
			});
		}

		[Test]
		public void AFailingRowThatIsFiniteIsNotPrintedAsLessThanOne()
		{
			var res = new List<NorsokFormulaResult>
			{
				new() { Section = "6.4.3.6", Title = "x", Utilization = 1.2, Passed = false },
			};
			string html = NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", res) });

			Assert.That(html, Does.Contain("(= 1.2000 &gt; 1.0)"));
		}
	}
}
