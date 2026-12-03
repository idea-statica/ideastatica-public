using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>Wording and number-format details of the report that a reviewer reads as defects.</summary>
	[TestFixture]
	public class ReportCosmeticsTests
	{
		private static string Report(IReadOnlyList<(string, List<NorsokFormulaResult>)> results,
			(int Active, int Total)? loadEffects = null, IReadOnlyDictionary<string, JointTopology>? topologies = null) =>
			NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon", results, loadEffectCounts: loadEffects, topologies: topologies);

		[TestCase(2, 3, "the remaining 1 is switched off")]
		[TestCase(1, 4, "the remaining 3 are switched off")]
		public void TheRemainingLoadEffectsAgreeInNumber(int active, int total, string expected)
		{
			string html = Report(new List<(string, List<NorsokFormulaResult>)>(), (active, total));

			Assert.That(html, Does.Contain(expected));
		}

		[Test]
		public void ASingleBraceJointDoesNotClaimOneOfOneBracesAgreesWithTheOthers()
		{
			var members = new List<JointMemberData>
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 45.0, 0.0, 150),
			};
			var loads = new List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect> { SyntheticJoint.Load(1, (2, 100e3)) };
			var results = new List<NorsokFormulaResult>();
			JointTopology? topo = null;
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(members, loads, results, 0.0, t => topo = t);

			string html = Report(new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo! });

			Assert.Multiple(() =>
			{
				Assert.That(topo!.BracesMeta.Count, Is.EqualTo(1), "rig: one brace");
				Assert.That(html, Does.Contain("This joint has one brace, so there is no angle between brace planes."));
				Assert.That(html, Does.Not.Contain("1 of 1</b> braces"));
			});
		}

		[Test]
		public void AnAssumptionCardCarriesNoUtilisationBadgeBesideItsAssumptionLabel()
		{
			var note = new NorsokFormulaResult { Section = "6.4.3.1", Title = "Assumption probe", IsNote = true };
			string html = Report(new List<(string, List<NorsokFormulaResult>)> { ("CON1", new List<NorsokFormulaResult> { note }) });
			int start = html.LastIndexOf("<details class='check-card", html.IndexOf("Assumption probe", StringComparison.Ordinal), StringComparison.Ordinal);
			string card = html.Substring(start, html.IndexOf("</details>", start, StringComparison.Ordinal) - start);

			Assert.Multiple(() =>
			{
				Assert.That(card, Does.Not.Contain("util-badge"));
				Assert.That(card, Does.Contain("ASSUMPTION"));
			});
		}

		[Test]
		public void AStressThatRoundsToZeroIsPrintedWithoutASign()
		{
			var inp = Joint64Input.FromSI(
				D: 0.141, T: 0.0065, fyChord: 355e6, d: 0.102, t: 0.0065, fyBrace: 355e6,
				thetaDeg: 45.0, g: 0.047, frK: 0.0, frY: 1.0, frX: 0.0,
				nSd: -88.8e3, mipSd: -1.2e3, mopSd: 2.4e3,
				sigmaASd: 9.27e6, sigmaMySd: -1.0e3, sigmaMzSd: 0.0, gammaM: 1.15);
			var res = Norsok64Engine.CheckJoint(inp);
			var row = new JointCheckRow
			{
				Name = "M3", Engine = res, Inputs = inp,
				ChordStress = new ChordStressRow
				{
					Name = "M3", SigmaA = 9.27e6, SigmaMy = -1.0e3, A = 2.7477e-3, I = 6.1e-6, R = 0.0705, Side = 1,
				},
				Classification = new KyxClass { Name = "M3", FrY = 1.0, NSd = -88.8e3 },
				DomClass = "Y", Util = res.UtilWeighted, Passed = res.Passed, WithinRange = res.WithinRange,
			};
			string html = NorsokHtmlReportGenerator.GenerateDerivationPage(row, "M3", "CON1", "LE1", "1", "PASS", new DisplaySettings());

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain(@"=\;0.0\,\mathrm{MPa}"));
				Assert.That(html, Does.Not.Contain(@"-0.0\,\mathrm{MPa}"));
			});
		}
	}
}
