using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The joint classes are listed K, X, Y wherever the app or the report names them together:
	/// the order of §6.4.2 ("subdivided into K, X and Y components") and of the allocation itself
	/// (K first, the leftover across the chord is X, the rest is Y). The shares are all different
	/// so a swapped pair shows.
	/// </summary>
	[TestFixture]
	public class ClassOrderTests
	{
		private const double FrK = 0.19, FrX = 0.43, FrY = 0.38;

		private static JointCheckRow Row()
		{
			var inp = Joint64Input.FromSI(
				D: 0.141, T: 0.0065, fyChord: 355e6,
				d: 0.102, t: 0.0065, fyBrace: 355e6,
				thetaDeg: 45.0, g: 0.047,
				frK: FrK, frY: FrY, frX: FrX,
				nSd: -88.8e3, mipSd: -1.2e3, mopSd: 2.4e3,
				sigmaASd: 0.0, sigmaMySd: 0.0, sigmaMzSd: 0.0,
				gammaM: 1.15);
			var res = Norsok64Engine.CheckJoint(inp);
			return new JointCheckRow
			{
				Name = "M3", Skipped = false, Engine = res, Inputs = inp,
				Classification = new KyxClass { Name = "M3", FrK = FrK, FrY = FrY, FrX = FrX, NSd = -88.8e3 },
				DomClass = "X",
				Util = res.UtilWeighted, Passed = res.Passed,
				NRdWeighted = res.NRdWeighted, MRdIp = res.MRdIp, MRdOp = res.MRdOp,
				WithinRange = res.WithinRange, ChordOverstressed = res.ChordOverstressed,
			};
		}

		private static string Page() =>
			NorsokHtmlReportGenerator.GenerateDerivationPage(Row(), "M3", "CON1", "LE1", "1", "PASS", new DisplaySettings());

		private static void InOrder(string text, params string[] parts)
		{
			int at = -1;
			foreach (string p in parts)
			{
				int i = text.IndexOf(p, at + 1, StringComparison.Ordinal);
				Assert.That(i, Is.GreaterThan(at), $"'{p}' missing or out of order in: {text}");
				at = i;
			}
		}

		[Test]
		public void TheCardTitleListsKThenXThenY()
		{
			string title = Joint64ReportAdapter.TitleOf(Row(), new DisplaySettings());
			Assert.That(title, Does.Match(@"\(K 19[^/]*/ X 43[^/]*/ Y 38[^)]*\)"));
		}

		[Test]
		public void TheClassificationRowListsKThenXThenY()
		{
			Assert.That(Page(), Does.Match(@"K 19[^&]*&middot; X 43[^&]*&middot; Y 38"));
		}

		[Test]
		public void TheModeBlocksComeKThenXThenY()
		{
			InOrder(Page(), "Mode K", "Mode X", "Mode Y");
		}

		[Test]
		public void TheWeightedResistanceListsKThenXThenY()
		{
			string html = Page();
			InOrder(html, "<tr><td>K</td>", "<tr><td>X</td>", "<tr><td>Y</td>");
			string step = html.Substring(html.IndexOf("Weighted axial resistance &mdash;", StringComparison.Ordinal));
			InOrder(step, "0.190", "0.430", "0.380");
		}
	}
}
