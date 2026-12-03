namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// The §6.4.3.1 validity range as ONE test with a tolerance, shared by the engine's validity flags,
	/// its limiting-pass trigger and the topology builder's range warnings, so they cannot disagree.
	///
	/// A value exactly on a limit is IN range. The tolerance absorbs floating-point noise (a nominal
	/// 30 deg brace reads 29.999999999999993 deg from acos); it is 1e-6 deg for theta and the same
	/// relative size (1e-6 / 30) for beta, gamma and g/D.
	/// </summary>
	public static class RangeLimits
	{
		public const double BetaMin = 0.2, BetaMax = 1.0;
		public const double GammaMin = 10.0, GammaMax = 50.0;
		public const double ThetaMinDeg = 30.0, ThetaMaxDeg = 90.0;
		public const double GapRatioMin = -0.6;

		public const double ThetaToleranceDeg = 1e-6;
		public const double RelativeTolerance = ThetaToleranceDeg / ThetaMinDeg;

		public static bool BetaInRange(double beta) => Within(beta, BetaMin, BetaMax);

		public static bool GammaInRange(double gamma) => Within(gamma, GammaMin, GammaMax);

		public static bool ThetaInRange(double thetaDeg)
			=> thetaDeg >= ThetaMinDeg - ThetaToleranceDeg && thetaDeg <= ThetaMaxDeg + ThetaToleranceDeg;

		/// <summary>g/D &gt;= -0.6; only K joints depend on it.</summary>
		public static bool GapRatioInRange(double gapRatio)
			=> gapRatio >= GapRatioMin - RelativeTolerance * Math.Abs(GapRatioMin);

		public static bool AllInRange(double beta, double gamma, double thetaDeg)
			=> BetaInRange(beta) && GammaInRange(gamma) && ThetaInRange(thetaDeg);

		private static bool Within(double v, double min, double max)
			=> v >= min - RelativeTolerance * Math.Abs(min) && v <= max + RelativeTolerance * Math.Abs(max);
	}
}
