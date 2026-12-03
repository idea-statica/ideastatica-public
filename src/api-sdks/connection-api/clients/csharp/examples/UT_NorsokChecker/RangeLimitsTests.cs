using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	[TestFixture]
	public class RangeLimitsTests
	{
		[TestCase(0.2, true)]
		[TestCase(1.0, true)]
		[TestCase(0.2 * (1 - 1e-9), true, TestName = "below 0.2 by 1e-9 relative (noise)")]
		[TestCase(1.0 * (1 + 1e-9), true, TestName = "above 1.0 by 1e-9 relative (noise)")]
		[TestCase(0.2 * (1 - 1e-6), false, TestName = "below 0.2 by 1e-6 relative (real)")]
		[TestCase(1.0 * (1 + 1e-6), false, TestName = "above 1.0 by 1e-6 relative (real)")]
		[TestCase(0.19, false)]
		[TestCase(1.01, false)]
		[TestCase(double.NaN, false)]
		public void Beta(double beta, bool expected) => Assert.That(RangeLimits.BetaInRange(beta), Is.EqualTo(expected));

		[TestCase(10.0, true)]
		[TestCase(50.0, true)]
		[TestCase(50.0 * (1 + 1e-9), true, TestName = "above 50 by 1e-9 relative (noise)")]
		[TestCase(10.0 * (1 - 1e-9), true, TestName = "below 10 by 1e-9 relative (noise)")]
		[TestCase(50.0 * (1 + 1e-6), false, TestName = "above 50 by 1e-6 relative (real)")]
		[TestCase(10.0 * (1 - 1e-6), false, TestName = "below 10 by 1e-6 relative (real)")]
		[TestCase(9.9, false)]
		[TestCase(50.1, false)]
		public void Gamma(double gamma, bool expected) => Assert.That(RangeLimits.GammaInRange(gamma), Is.EqualTo(expected));

		[TestCase(30.0, true)]
		[TestCase(90.0, true)]
		[TestCase(29.999999999999993, true, TestName = "acos of a 30 deg brace")]
		[TestCase(30.0 - 1e-7, true)]
		[TestCase(90.0 + 1e-7, true)]
		[TestCase(30.0 - 1e-5, false)]
		[TestCase(90.0 + 1e-5, false)]
		[TestCase(29.9, false)]
		[TestCase(90.1, false)]
		public void Theta(double thetaDeg, bool expected) => Assert.That(RangeLimits.ThetaInRange(thetaDeg), Is.EqualTo(expected));

		[TestCase(-0.6, true)]
		[TestCase(-0.6 - 1e-9, true, TestName = "below -0.6 by 1e-9 (noise)")]
		[TestCase(-0.6 - 1e-6, false, TestName = "below -0.6 by 1e-6 (real)")]
		[TestCase(-0.5999, true)]
		[TestCase(-0.6001, false)]
		[TestCase(0.0, true)]
		[TestCase(5.0, true, TestName = "no upper limit")]
		public void GapRatio(double gD, bool expected) => Assert.That(RangeLimits.GapRatioInRange(gD), Is.EqualTo(expected));

		[Test]
		public void TheToleranceIsOneMicroDegreeForTheta_AndTheSameRelativeSizeElsewhere()
		{
			Assert.Multiple(() =>
			{
				Assert.That(RangeLimits.ThetaToleranceDeg, Is.EqualTo(1e-6));
				Assert.That(RangeLimits.RelativeTolerance * 30.0, Is.EqualTo(1e-6).Within(1e-15));
			});
		}

		[Test]
		public void AllInRange_RequiresEveryParameter()
		{
			Assert.Multiple(() =>
			{
				Assert.That(RangeLimits.AllInRange(0.5, 20, 45), Is.True);
				Assert.That(RangeLimits.AllInRange(0.5, 20, 29.9), Is.False);
				Assert.That(RangeLimits.AllInRange(0.5, 51, 45), Is.False);
				Assert.That(RangeLimits.AllInRange(0.1, 20, 45), Is.False);
			});
		}
	}
}
