using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Chapter 3 states the readings of decisions N1, d, e and f, and no longer calls the exact
	/// K/Y/X shares conservative.
	/// </summary>
	[TestFixture]
	public class ReportMethodChapterTests
	{
		private static readonly string Html = Build();

		private static string Build()
		{
			var (topo, results) = ReportNotesTests.Joint(60.0, withWarning: false);
			return NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo });
		}

		[Test]
		public void TheExactSharesAreStatedAndNotCalledConservative()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("assigns the brace forces to K, X and Y exactly"));
				Assert.That(Html, Does.Contain("The 10 % rule of &sect;6.4.2 is not applied"));
				Assert.That(Html, Does.Not.Contain("simplification"));
				Assert.That(Html, Does.Not.Contain("gives no allocation rule"));
				Assert.That(Html, Does.Not.Contain("can go either way"));
				Assert.That(Html, Does.Not.Contain("on the safe side where Q<sub>g</sub> &gt; 1"));
			});
		}

		[Test]
		public void TheReportPrintsTable61WithoutClaimingToWriteIntoTheProject()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("Table 6-1 &mdash; Material Factors</h3>"));
				Assert.That(Html, Does.Contain("the &sect;6.4 checks in this report use &gamma;<sub>M</sub> = 1.15").IgnoreCase);
				Assert.That(Html, Does.Not.Contain("writes these factors"));
				Assert.That(Html, Does.Not.Contain("The model is modified"));
				Assert.That(Html, Does.Not.Contain("writes into the project"));
				Assert.That(Html, Does.Not.Contain("Applied to Project"));
			});
		}

		[Test]
		public void TheLimitingPassKeepsTheActualDimensionsAndTakesTheLesserResistance()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("set to the infringed limit, keeping the actual d, D, T and t; sin&thinsp;&theta; uses the limited &theta;"));
				Assert.That(Html, Does.Contain("is the lesser of the two calculations"));
			});
		}

		[Test]
		public void AMixedBraceUsesTheArithmeticAverageWeightedByTheShares()
		{
			Assert.That(Html, Does.Contain("arithmetic average of the class resistances, weighted by each class's share of the axial force (&sect;6.4.3.2"));
		}

		[Test]
		public void AKGapOverDKeepsKWithQgAndShowsANote()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("<strong>K gaps (&sect;6.4.1).</strong>"));
				Assert.That(Html, Does.Contain("so the check keeps K with Q<sub>g</sub> and shows the note"));
			});
		}

		[Test]
		public void TheMagnitudesParagraphSaysTheClauseHasNoBarsAndTheToolTakesMagnitudes()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("The clause writes the axial and out-of-plane terms without absolute-value bars"));
				Assert.That(Html, Does.Contain("this check uses their <em>magnitudes</em>"));
				Assert.That(Html, Does.Not.Contain("terms unsigned"));
			});
		}

		[Test]
		public void TheGoverningStateRuleSaysAFailingStateBeatsAPassingOne()
		{
			Assert.Multiple(() =>
			{
				Assert.That(Html, Does.Contain("A failing state governs over any passing one, whatever the utilisations; "
					+ "otherwise the state with the highest utilisation governs"));
				Assert.That(Html, Does.Not.Contain("and the state with the highest utilisation governs"));
			});
		}
	}
}
