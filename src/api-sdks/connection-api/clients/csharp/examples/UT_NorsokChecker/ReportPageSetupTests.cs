using System.Text.RegularExpressions;
using NorsokChecker.Models;
using NorsokChecker.Services;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The PDF is printed on the page the page setup asks for. WebView2 takes the orientation and the
	/// margins from the document's @page rule over its own print settings, so the report's @page rules
	/// must carry the setup and nothing else may set a page size or margin.
	/// </summary>
	[TestFixture]
	public class ReportPageSetupTests
	{
		private static readonly Regex Style = new(@"<style>(.*?)</style>", RegexOptions.Singleline);
		private static readonly Regex Comment = new(@"/\*.*?\*/", RegexOptions.Singleline);
		private static readonly Regex PageRule = new(@"@page\s*\{([^{}]*)\}");

		private static List<string> PageSizeAndMargins(string html) =>
			Style.Matches(html)
				.SelectMany(s => PageRule.Matches(Comment.Replace(s.Groups[1].Value, "")))
				.SelectMany(m => m.Groups[1].Value.Split(';'))
				.Select(d => Regex.Replace(d.Trim(), @"\s+", " "))
				.Where(d => d.StartsWith("size:", StringComparison.Ordinal) || d.StartsWith("margin:", StringComparison.Ordinal))
				.ToList();

		private static string Report(PageSetup? setup) =>
			NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon", new List<(string, List<NorsokFormulaResult>)>(),
				pageCss: NorsokHtmlReportGenerator.PageCss(setup));

		[Test]
		public void TheReportIsLaidOutOnThePageTheSetupAsksFor()
		{
			var setup = new PageSetup
			{
				IsLetter = true, Landscape = true,
				MarginLeftMm = 30, MarginRightMm = 10, MarginTopMm = 25, MarginBottomMm = 12.5,
			};

			Assert.That(PageSizeAndMargins(Report(setup)),
				Is.EqualTo(new[] { "size: 279.4mm 215.9mm", "margin: 25mm 10mm 12.5mm 30mm" }));
		}

		[Test]
		public void WithoutASetupTheReportIsLaidOutOnTheDefaultPage()
		{
			string expectedSize = "size: 210mm 297mm", expectedMargin = "margin: 20mm 15mm 20mm 15mm";

			Assert.Multiple(() =>
			{
				Assert.That(PageSizeAndMargins(Report(null)), Is.EqualTo(new[] { expectedSize, expectedMargin }));
				Assert.That(PageSizeAndMargins(NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
					new List<(string, List<NorsokFormulaResult>)>())), Is.EqualTo(new[] { expectedSize, expectedMargin }));
			});
		}
	}
}
