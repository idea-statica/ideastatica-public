using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The chord derivation says what was averaged: Begin is sign-converted to the internal force, the
	/// mean is (End - Begin)/2 with the divisor 2, a missing end counts as zero, and sigma_my is
	/// printed with the sign the code uses.
	/// </summary>
	[TestFixture]
	public class ReportChordMeanTests
	{
		private static string Page(params ChordSideLoad[] sides)
		{
			var inp = Joint64Input.FromSI(
				D: 0.141, T: 0.0065, fyChord: 355e6, d: 0.102, t: 0.0065, fyBrace: 355e6,
				thetaDeg: 45.0, g: 0.047, frK: 0.0, frY: 1.0, frX: 0.0,
				nSd: -88.8e3, mipSd: -1.2e3, mopSd: 2.4e3,
				sigmaASd: 9.27e6, sigmaMySd: 25.48e6, sigmaMzSd: 0.0, gammaM: 1.15);
			var res = Norsok64Engine.CheckJoint(inp);
			var st = new ChordStressRow
			{
				Name = "M3", SigmaA = 9.27e6, SigmaMy = 25.48e6, A = 2.7477e-3, I = 6.1e-6, R = 0.0705,
				NChord = sides.Sum(s => s.N) / 2.0, MipChord = 2.2047e3, Side = 1,
			};
			st.Sides.AddRange(sides);
			var row = new JointCheckRow
			{
				Name = "M3", Engine = res, Inputs = inp, ChordStress = st,
				Classification = new KyxClass { Name = "M3", FrY = 1.0, NSd = -88.8e3 },
				DomClass = "Y", Util = res.UtilWeighted, Passed = res.Passed, WithinRange = res.WithinRange,
			};
			return NorsokHtmlReportGenerator.GenerateDerivationPage(row, "M3", "CON1", "LE1", "1", "PASS", new DisplaySettings());
		}

		private static readonly ChordSideLoad Begin = new("Begin", 20.94e3, 1.9094e3, 0.0);
		private static readonly ChordSideLoad End = new("End", 30.0e3, 2.5e3, 0.0);

		[Test]
		public void BeginIsLabelledAsSignConvertedAndTheMeanAsEndPlusConvertedBeginOverTwo()
		{
			string html = Page(Begin, End);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("Begin &mdash; sign-converted to the internal force"));
				Assert.That(html, Does.Contain("<b>mean = (End + Begin<sub>conv.</sub>)/2</b>"));
				Assert.That(html, Does.Contain("(End &minus; Begin<sub>stored</sub>)/2"));
				Assert.That(html, Does.Contain("The divisor is always 2; an end with no loading counts as zero"));
				Assert.That(html, Does.Contain("<b>sign-converted</b>"));
				Assert.That(html, Does.Not.Contain("<b>average</b>"));
			});
		}

		[Test]
		public void TheMeanRowFollowsFromTheEndAndConvertedBeginRowsAsPrinted()
		{
			string html = Page(Begin, End);
			double Printed(string label)
			{
				var m = System.Text.RegularExpressions.Regex.Match(html,
					"<tr><td>(?:<b>)?" + System.Text.RegularExpressions.Regex.Escape(label)
					+ @"(?:</b>)?</td><td>(?:<b>)?(-?[\d.]+) kN");
				Assert.That(m.Success, Is.True, "no N row labelled " + label);
				return double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
			}

			double begin = Printed("Begin &mdash; sign-converted to the internal force");
			double end = Printed("End");
			double mean = Printed("mean = (End + Begin<sub>conv.</sub>)/2");

			Assert.That((end + begin) / 2.0, Is.EqualTo(mean).Within(0.051));
		}

		[Test]
		public void TheMeanIsPrintedAsASubstitutionWithDivisorTwo()
		{
			string html = Page(Begin, End);

			Assert.That(html, Does.Contain(@"\dfrac{30.000\,\mathrm{kN} + 20.940\,\mathrm{kN}}{2}"));
		}

		[Test]
		public void AMissingEndIsAZeroRowAndTheDivisorStaysTwo()
		{
			string html = Page(Begin);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("End &mdash; no loading, counted as zero"));
				Assert.That(html, Does.Contain(@"\dfrac{0\,\mathrm{kN} + 20.940\,\mathrm{kN}}{2}"));
			});
		}

		[Test]
		public void SigmaMyIsPrintedWithoutTheOldNegation()
		{
			string html = Page(Begin, End);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain(@"\sigma_{my,Sd} = \dfrac{M_{y,chord}"));
				Assert.That(html, Does.Not.Contain("sign FLIPPED"));
				Assert.That(html, Does.Not.Contain(@"= -\dfrac{M_{y,chord}"));
			});
		}
	}
}
