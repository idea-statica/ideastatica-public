using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// K/X/Y classification: every brace force is used once (decision C4, per-side proportional
	/// allocation) and X pairs only forces that act against each other on the chord (decision F5).
	/// Expected values are worked by hand from the formulas in decisions.md, not read back from the code.
	/// q = N_Sd * sin(theta) * side, so at 90 deg on side +1 a brace's q equals its N_Sd.
	/// </summary>
	[TestFixture]
	public class KyxClassifierTests
	{
		private const double Tol = 1e-9;

		private static KyxClassifier.BraceGeom B(string name, double nSd, int side = 1, double thetaDeg = 90.0)
			=> new(name, side, thetaDeg, nSd);

		private static BraceGap Gap(string a, string b, double gapM, int side = 1)
			=> new() { A = a, B = b, GapM = gapM, Side = side, Adjacent = true };

		private static Dictionary<string, KyxClass> Run(KyxClassifier.BraceGeom[] braces, params BraceGap[] gaps)
			=> KyxClassifier.Classify(braces, gaps).ToDictionary(r => r.Name);

		private static void AssertEquilibriumAndBounds(IReadOnlyCollection<KyxClass> rows)
		{
			double sumQ = rows.Sum(r => r.QTrans);
			double sumYq = rows.Sum(r => r.FrY * Math.Abs(r.QTrans) * Math.Sign(r.QTrans));
			double scale = Math.Max(rows.Sum(r => Math.Abs(r.QTrans)), 1.0);
			Assert.That(Math.Abs(sumYq - sumQ) / scale, Is.LessThan(1e-9),
				"sum of (Y share * q) must equal the net transverse force");
			foreach (var r in rows)
			{
				Assert.That(r.FrK, Is.InRange(-Tol, 1 + Tol), r.Name + " FrK");
				Assert.That(r.FrX, Is.InRange(-Tol, 1 + Tol), r.Name + " FrX");
				Assert.That(r.FrY, Is.InRange(-Tol, 1 + Tol), r.Name + " FrY");
				Assert.That(r.FrK + r.FrX + r.FrY, Is.EqualTo(1.0).Within(Tol), r.Name + " shares sum");
			}
		}

		private static KComponent Via(KyxClass row, string partner)
			=> row.KComponents.Single(k => k.Partner == partner);

		[Test]
		public void UnbalancedSide_UsesTheCompressionOnce()
		{
			// c4-partner-reuse.html case 2 / fig-k-allocation.html: A +800, B -1000, C +800.
			// K_bal = min(1600, 1000) = 1000; f_AB = f_CB = 1000 * (800/1600) * (1000/1000) = 500.
			var r = Run(new[] { B("A", 800), B("B", -1000), B("C", 800) },
				Gap("A", "B", 0.05), Gap("B", "C", 0.06), Gap("A", "C", 0.20));

			foreach (var n in new[] { "A", "C" })
			{
				Assert.That(r[n].FrK, Is.EqualTo(0.625).Within(Tol), n + " K");
				Assert.That(r[n].FrY, Is.EqualTo(0.375).Within(Tol), n + " Y");
				Assert.That(r[n].FrX, Is.EqualTo(0.0).Within(Tol), n + " X");
			}
			Assert.That(r["B"].FrK, Is.EqualTo(1.0).Within(Tol));
			Assert.That(r["B"].FrY, Is.EqualTo(0.0).Within(Tol));

			Assert.That(r["A"].KComponents, Has.Count.EqualTo(1));
			Assert.That(Via(r["A"], "B").Q, Is.EqualTo(500.0).Within(Tol));
			Assert.That(Via(r["A"], "B").Frac, Is.EqualTo(0.625).Within(Tol));
			Assert.That(Via(r["A"], "B").GapM, Is.EqualTo(0.05).Within(Tol));
			Assert.That(Via(r["C"], "B").GapM, Is.EqualTo(0.06).Within(Tol));
			Assert.That(r["B"].KComponents, Has.Count.EqualTo(2));
			Assert.That(Via(r["B"], "A").Frac, Is.EqualTo(0.5).Within(Tol));
			Assert.That(Via(r["B"], "C").Frac, Is.EqualTo(0.5).Within(Tol));
			Assert.That(Via(r["B"], "A").GapM, Is.EqualTo(0.05).Within(Tol));
			Assert.That(Via(r["B"], "C").GapM, Is.EqualTo(0.06).Within(Tol));

			double sumY = r.Values.Sum(x => x.FrY * Math.Abs(x.QTrans));
			Assert.That(sumY, Is.EqualTo(600.0).Within(1e-7));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void BalancedSide_IsAllK()
		{
			// c4-partner-reuse.html case 1: A +500, B -1000, C +500; K_bal = 1000, f = 500 at each pair.
			var r = Run(new[] { B("A", 500), B("B", -1000), B("C", 500) },
				Gap("A", "B", 0.05), Gap("B", "C", 0.06), Gap("A", "C", 0.20));

			foreach (var n in new[] { "A", "B", "C" })
			{
				Assert.That(r[n].FrK, Is.EqualTo(1.0).Within(Tol), n);
				Assert.That(r[n].FrY, Is.EqualTo(0.0).Within(Tol), n);
			}
			Assert.That(Via(r["B"], "A").Frac, Is.EqualTo(0.5).Within(Tol));
			Assert.That(Via(r["B"], "C").Frac, Is.EqualTo(0.5).Within(Tol));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void FourBraces_ShareInProportionToTheForces()
		{
			// v2-four-braces.html: A +700, B -300, C +400, D -900. sum P = 1100, sum N = 1200, K_bal = 1100.
			// f_AB = 1100*(700/1100)*(300/1200) = 175   f_AD = 1100*(700/1100)*(900/1200) = 525
			// f_CB = 1100*(400/1100)*(300/1200) = 100   f_CD = 1100*(400/1100)*(900/1200) = 300
			var gaps = new[]
			{
				Gap("A", "B", 0.050), Gap("B", "C", 0.050), Gap("C", "D", 0.050),
				Gap("A", "C", 0.268), Gap("B", "D", 0.319), Gap("A", "D", 0.537),
			};
			var r = Run(new[] { B("A", 700), B("B", -300), B("C", 400), B("D", -900) }, gaps);

			Assert.That(Via(r["A"], "B").Frac, Is.EqualTo(175.0 / 700).Within(Tol));
			Assert.That(Via(r["A"], "B").GapM, Is.EqualTo(0.050).Within(Tol));
			Assert.That(Via(r["A"], "D").Frac, Is.EqualTo(525.0 / 700).Within(Tol));
			Assert.That(Via(r["A"], "D").GapM, Is.EqualTo(0.537).Within(Tol));
			Assert.That(r["A"].FrK, Is.EqualTo(1.0).Within(Tol));

			Assert.That(Via(r["B"], "A").Frac, Is.EqualTo(175.0 / 300).Within(Tol));
			Assert.That(Via(r["B"], "C").Frac, Is.EqualTo(100.0 / 300).Within(Tol));
			Assert.That(r["B"].FrK, Is.EqualTo(275.0 / 300).Within(Tol));
			Assert.That(r["B"].FrY, Is.EqualTo(25.0 / 300).Within(Tol));

			Assert.That(Via(r["C"], "B").Frac, Is.EqualTo(100.0 / 400).Within(Tol));
			Assert.That(Via(r["C"], "D").Frac, Is.EqualTo(300.0 / 400).Within(Tol));
			Assert.That(r["C"].FrK, Is.EqualTo(1.0).Within(Tol));

			Assert.That(Via(r["D"], "A").Frac, Is.EqualTo(525.0 / 900).Within(Tol));
			Assert.That(Via(r["D"], "A").GapM, Is.EqualTo(0.537).Within(Tol));
			Assert.That(Via(r["D"], "C").Frac, Is.EqualTo(300.0 / 900).Within(Tol));
			Assert.That(r["D"].FrK, Is.EqualTo(825.0 / 900).Within(Tol));
			Assert.That(r["D"].FrY, Is.EqualTo(75.0 / 900).Within(Tol));

			Assert.That(r.Values.Sum(x => x.FrY * Math.Abs(x.QTrans) * Math.Sign(x.QTrans)),
				Is.EqualTo(-100.0).Within(1e-7));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void FourBraces_DoNotDependOnTheOrderOfTheInput()
		{
			var gaps = new[]
			{
				Gap("A", "B", 0.050), Gap("B", "C", 0.050), Gap("C", "D", 0.050),
				Gap("A", "C", 0.268), Gap("B", "D", 0.319), Gap("A", "D", 0.537),
			};
			var forward = Run(new[] { B("A", 700), B("B", -300), B("C", 400), B("D", -900) }, gaps);
			var shuffled = Run(new[] { B("D", -900), B("A", 700), B("C", 400), B("B", -300) }, gaps);

			foreach (var n in forward.Keys)
			{
				Assert.That(shuffled[n].FrK, Is.EqualTo(forward[n].FrK).Within(Tol), n + " K");
				Assert.That(shuffled[n].FrY, Is.EqualTo(forward[n].FrY).Within(Tol), n + " Y");
				foreach (var kc in forward[n].KComponents)
					Assert.That(Via(shuffled[n], kc.Partner).Frac, Is.EqualTo(kc.Frac).Within(Tol), n + "/" + kc.Partner);
			}
		}

		[Test]
		public void KtJoint_SplitsTheBalancedBraceInProportionToTheTwoPartners()
		{
			// Reviewer's M13: A +455460, B +230042, C -683190. sum P = 685502, sum N = 683190, K_bal = 683190.
			// C via A: 455460/685502 = 0.66442, via B: 230042/685502 = 0.33558 (the reviewer's 0.33558 / 0.66442).
			// A and B: 683190/685502 = 0.99663 K. Left for Y: 685502 - 683190 = 2312.
			var r = Run(new[] { B("A", 455460), B("B", 230042), B("C", -683190) },
				Gap("A", "B", 0.030), Gap("A", "C", 0.0084), Gap("B", "C", 0.0087));

			Assert.That(Via(r["C"], "A").Frac, Is.EqualTo(0.66442).Within(1e-4));
			Assert.That(Via(r["C"], "A").GapM, Is.EqualTo(0.0084).Within(Tol));
			Assert.That(Via(r["C"], "B").Frac, Is.EqualTo(0.33558).Within(1e-4));
			Assert.That(Via(r["C"], "B").GapM, Is.EqualTo(0.0087).Within(Tol));
			Assert.That(r["C"].FrK, Is.EqualTo(1.0).Within(Tol));

			Assert.That(r["A"].FrK, Is.EqualTo(0.9966).Within(5e-5));
			Assert.That(r["B"].FrK, Is.EqualTo(0.9966).Within(5e-5));
			Assert.That(r["A"].KComponents, Has.Count.EqualTo(1));
			Assert.That(r["A"].KComponents[0].Partner, Is.EqualTo("C"));

			double sumY = r.Values.Sum(x => x.FrY * Math.Abs(x.QTrans));
			Assert.That(sumY, Is.EqualTo(2312.0).Within(1e-6));
			AssertEquilibriumAndBounds(r.Values);
		}

		// fig-x-sense.html: A top, tension 1000 at 45 deg (q = +707.1068); B top, compression 500 at 45 deg
		// (q = -353.5534); C on the other side at 90 deg, |q| = 300. A and B balance 353.5534 as K, so A has
		// 353.5534 left over (q > 0, up). q = N * sin(theta) * side: C in compression on side -1 has q = +300,
		// C in tension has q = -300.
		private static KyxClassifier.BraceGeom[] SenseJoint(double cNSd, params KyxClassifier.BraceGeom[] more)
			=> new[]
			{
				B("A", 1000, 1, 45), B("B", -500, 1, 45), B("C", cNSd, -1, 90),
			}.Concat(more).ToArray();

		private static readonly BraceGap[] SenseGaps = { Gap("A", "B", 0.05) };

		[Test]
		public void OppositeSideBraceActingTheSameWayOnTheChordIsBeamShear()
		{
			// C compression below pushes the chord up like A pulls it up: beam shear, never X.
			var r = Run(SenseJoint(-300), SenseGaps);

			Assert.That(r["A"].FrK, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["A"].FrX, Is.EqualTo(0.0).Within(Tol));
			Assert.That(r["A"].FrY, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["C"].FrX, Is.EqualTo(0.0).Within(Tol));
			Assert.That(r["C"].FrY, Is.EqualTo(1.0).Within(Tol));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void OppositeSideBraceActingAgainstTheChordForceIsX()
		{
			// C tension below pulls the chord down against A's upward pull: X = min(353.5534, 300) = 300.
			// A: K 0.5, X 300/707.1068 = 0.42426, Y 0.5 - 0.42426 = 0.07574.  C: 100 % X.
			var r = Run(SenseJoint(300), SenseGaps);

			double qA = 1000 * Math.Sin(Math.PI / 4);
			Assert.That(r["A"].FrK, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["A"].FrX, Is.EqualTo(300.0 / qA).Within(Tol));
			Assert.That(r["A"].FrX, Is.EqualTo(0.4243).Within(5e-5));
			Assert.That(r["A"].FrY, Is.EqualTo(0.0757).Within(5e-5));
			Assert.That(r["C"].FrX, Is.EqualTo(1.0).Within(Tol));
			Assert.That(r["C"].FrY, Is.EqualTo(0.0).Within(Tol));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void XIsPairedFromTheLeftoversOfTheOppositeSideAfterItsOwnK()
		{
			// f5-x-classification.html example 2: the same joint plus D below, tension 600 at 90 deg (q = -600).
			// Below: C (q = +300, compression) and D (q = -600) balance 300 as K; D keeps 300 (q < 0).
			// A's 353.5534 (q > 0) meets D's 300 (q < 0): X = 300.  A: K 0.5, X 0.42426, Y 0.07574.
			// D: K 0.5, X 0.5.  C: 100 % K.
			var r = Run(SenseJoint(-300, B("D", 600, -1, 90)),
				Gap("A", "B", 0.05), Gap("C", "D", 0.05, -1));

			double qA = 1000 * Math.Sin(Math.PI / 4);
			Assert.That(r["C"].FrK, Is.EqualTo(1.0).Within(Tol));
			Assert.That(r["D"].FrK, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["D"].FrX, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["D"].FrY, Is.EqualTo(0.0).Within(Tol));
			Assert.That(r["A"].FrK, Is.EqualTo(0.5).Within(Tol));
			Assert.That(r["A"].FrX, Is.EqualTo(300.0 / qA).Within(Tol));
			Assert.That(r["A"].FrY, Is.EqualTo(0.5 - 300.0 / qA).Within(Tol));
			Assert.That(r["B"].FrY, Is.EqualTo(0.0).Within(Tol));
			AssertEquilibriumAndBounds(r.Values);
		}

		[Test]
		public void ABraceBalancedUpToRoundingIsPureK()
		{
			// A +9586418 N is balanced exactly by B -1427164.558 and C -8159253.442 (they sum to A). The
			// proportional shares f_AB + f_AC fall one ulp (1.86e-9 N) short of A, which is rounding, not a leftover.
			var r = Run(new[] { B("A", 9586418.0), B("B", -1427164.558), B("C", -8159253.442) },
				Gap("A", "B", 0.05), Gap("A", "C", 0.06));

			Assert.That(r["A"].FrK, Is.EqualTo(1.0));
			Assert.That(r["A"].FrY, Is.EqualTo(0.0));
			Assert.That(r["A"].FrX, Is.EqualTo(0.0));
		}
	}
}
