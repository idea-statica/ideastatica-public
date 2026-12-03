using NorsokChecker.Models;
using NorsokChecker.Services;

namespace UT_NorsokChecker
{
	/// <summary>The summary box of the report.</summary>
	[TestFixture]
	public class ReportSummaryTests
	{
		[Test]
		public void TheGoverningLineNamesTheConnectionAsWellAsTheMember()
		{
			var low = new NorsokFormulaResult { Section = "6.4.3.6", Title = "Tubular Joint", Utilization = 0.62, Passed = true };
			var high = new NorsokFormulaResult { Section = "6.4.3.6", Title = "Tubular Joint", Utilization = 1.938, Passed = false };
			string html = NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)>
				{
					("CON1", new List<NorsokFormulaResult> { low }),
					("CON2", new List<NorsokFormulaResult> { high }),
				});

			Assert.That(html, Does.Contain("Governing: CON2 &mdash; &sect;6.4.3.6"));
		}
	}
}
