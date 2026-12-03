using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Decision F5 on joints of its own: the X pool takes a brace of the opposite chord side only when its
	/// transverse force q acts against the force of the brace it is paired with. q = N_Sd * sin(theta) * side,
	/// so at 90 deg a tension brace on side +1 has q = +N and one on side -1 has q = -N; two forces with
	/// opposite q pull the chord apart (X), two with the same q are beam shear of the chord (Y).
	/// </summary>
	[TestFixture]
	public class XPoolSenseTests
	{
		private const double Tol = 1e-9;

		private static KyxClassifier.BraceGeom B(string name, double nSd, int side)
			=> new(name, side, 90.0, nSd);

		private static Dictionary<string, KyxClass> Run(params KyxClassifier.BraceGeom[] braces)
			=> KyxClassifier.Classify(braces, Array.Empty<BraceGap>()).ToDictionary(r => r.Name);

		[Test]
		public void TwoTensionBracesOnOppositeSidesAreX()
		{
			// q_A = +400 (side +1), q_C = -400 (side -1): opposite, X_bal = min(400, 400) = 400
			var r = Run(B("A", 400, 1), B("C", 400, -1));

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].FrX, Is.EqualTo(1.0).Within(Tol), "A X");
				Assert.That(r["A"].FrY, Is.EqualTo(0.0).Within(Tol), "A Y");
				Assert.That(r["C"].FrX, Is.EqualTo(1.0).Within(Tol), "C X");
				Assert.That(r["C"].FrY, Is.EqualTo(0.0).Within(Tol), "C Y");
				Assert.That(r["A"].FrK + r["C"].FrK, Is.EqualTo(0.0).Within(Tol), "no K");
			});
		}

		[Test]
		public void ATensionAndACompressionBraceOnOppositeSidesAreYNotX()
		{
			// q_A = +400 (tension, side +1), q_D = (-400) * (-1) = +400 (compression, side -1): the same q, so
			// the chord is sheared, X_bal = 0 and both are Y
			var r = Run(B("A", 400, 1), B("D", -400, -1));

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].QTrans, Is.EqualTo(400.0).Within(Tol), "rig: q of A");
				Assert.That(r["D"].QTrans, Is.EqualTo(400.0).Within(Tol), "rig: q of D");
				Assert.That(r["A"].FrX, Is.EqualTo(0.0).Within(Tol), "A X");
				Assert.That(r["A"].FrY, Is.EqualTo(1.0).Within(Tol), "A Y");
				Assert.That(r["D"].FrX, Is.EqualTo(0.0).Within(Tol), "D X");
				Assert.That(r["D"].FrY, Is.EqualTo(1.0).Within(Tol), "D Y");
			});
		}

		[Test]
		public void TwoCompressionBracesOnOppositeSidesAreX()
		{
			// q_A = -400 (side +1), q_C = (-400) * (-1) = +400 (side -1): opposite, so X
			var r = Run(B("A", -400, 1), B("C", -400, -1));

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].FrX, Is.EqualTo(1.0).Within(Tol));
				Assert.That(r["C"].FrX, Is.EqualTo(1.0).Within(Tol));
			});
		}

		[Test]
		public void TheXShareIsTheSmallerForceAndTheRestIsY()
		{
			// q_A = +600, q_C = -200: X_bal = min(600, 200) = 200.
			// A: X = 200 / 600 = 1/3, Y = 2/3;  C: X = 1.  Sum(Y * q) = (2/3) * 600 = 400 = 600 - 200 = sum q.
			var r = Run(B("A", 600, 1), B("C", 200, -1));

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].FrX, Is.EqualTo(1.0 / 3.0).Within(Tol));
				Assert.That(r["A"].FrY, Is.EqualTo(2.0 / 3.0).Within(Tol));
				Assert.That(r["C"].FrX, Is.EqualTo(1.0).Within(Tol));
				Assert.That(r["C"].FrY, Is.EqualTo(0.0).Within(Tol));
			});
		}

		// The same two cases through the topology builder, which decides the side of each brace: both
		// braces at 90 deg in one plane, A on the +Y face of the chord (psi 0) and the other on the -Y face (psi 180).
		private static Dictionary<string, KyxClass> Built(double nA, double nOpposite)
		{
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 100),
				SyntheticJoint.Brace(3, "C", 90.0, 180.0, 100),
			}, SyntheticJoint.Load(1, (2, nA), (3, nOpposite)));

			return topo.Classification.Single().Rows.ToDictionary(r => r.Name);
		}

		[Test]
		public void ThroughTheTopology_TensionAgainstTensionAcrossTheChordIsX()
		{
			var r = Built(400e3, 400e3);

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].QTrans * r["C"].QTrans, Is.LessThan(0.0), "rig: the forces act against each other");
				Assert.That(r["A"].FrX, Is.EqualTo(1.0).Within(1e-9));
				Assert.That(r["C"].FrX, Is.EqualTo(1.0).Within(1e-9));
			});
		}

		[Test]
		public void ThroughTheTopology_TensionAgainstCompressionAcrossTheChordIsY()
		{
			var r = Built(400e3, -400e3);

			Assert.Multiple(() =>
			{
				Assert.That(r["A"].QTrans * r["C"].QTrans, Is.GreaterThan(0.0), "rig: the forces act the same way");
				Assert.That(r["A"].FrX, Is.EqualTo(0.0).Within(1e-9));
				Assert.That(r["C"].FrX, Is.EqualTo(0.0).Within(1e-9));
				Assert.That(r["A"].FrY, Is.EqualTo(1.0).Within(1e-9));
				Assert.That(r["C"].FrY, Is.EqualTo(1.0).Within(1e-9));
			});
		}
	}
}
