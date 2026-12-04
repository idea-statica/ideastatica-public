using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The joint-level numbers behind the K/Y/X shares of one load effect: what a reader needs to
	/// redo the allocation by hand. The reference case below was worked out independently of the
	/// C# code (kN, to 1e-3).
	/// </summary>
	[TestFixture]
	public class KyxAllocationTests
	{
		private const double Tol = 1e-3;

		private static KyxClassifier.BraceGeom B(string name, int side, double nSd, double thetaDeg)
			=> new(name, side, thetaDeg, nSd);

		private static KyxClassifier.BraceGeom[] Reference() => new[]
		{
			B("M1", +1, -38213.8090911191, 60),
			B("M3", +1, 160846.71863073632, 40),
			B("M4", -1, -14490.662252002348, 55),
			B("M5", -1, 14563.273053666337, 60),
			B("M6", -1, 20991.010179996443, 90),
		};

		private static double Kn(double n) => n / 1e3;

		[Test]
		public void TheReferenceJointExposesItsFaceBalances()
		{
			var a = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation;

			var plus = a.Faces.Single(f => f.Side == +1);
			var minus = a.Faces.Single(f => f.Side == -1);
			Assert.Multiple(() =>
			{
				Assert.That(a.Faces, Has.Count.EqualTo(2));
				Assert.That(Kn(plus.SumT), Is.EqualTo(103.390).Within(Tol));
				Assert.That(Kn(plus.SumC), Is.EqualTo(33.094).Within(Tol));
				Assert.That(Kn(plus.KBal), Is.EqualTo(33.094).Within(Tol));
				Assert.That(Kn(minus.SumT), Is.EqualTo(33.603).Within(Tol));
				Assert.That(Kn(minus.SumC), Is.EqualTo(11.870).Within(Tol));
				Assert.That(Kn(minus.KBal), Is.EqualTo(11.870).Within(Tol));
			});
		}

		[Test]
		public void TheReferenceJointExposesItsXPool()
		{
			var a = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation;

			var pool = a.XPools.Single();
			Assert.Multiple(() =>
			{
				Assert.That(pool.Tension, Is.True);
				Assert.That(Kn(pool.SumPlusFace), Is.EqualTo(70.296).Within(Tol));
				Assert.That(Kn(pool.SumMinusFace), Is.EqualTo(21.733).Within(Tol));
				Assert.That(Kn(pool.XBal), Is.EqualTo(21.733).Within(Tol));
			});
		}

		[Test]
		public void TheReferenceJointExposesEveryBracesAllocation()
		{
			var a = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation;
			var m = a.Braces.ToDictionary(b => b.Name);

			var expectedLeft = new Dictionary<string, double> { ["M1"] = 0, ["M3"] = 70.296, ["M4"] = 0, ["M5"] = 8.157, ["M6"] = 13.576 };
			var expectedY = new Dictionary<string, double> { ["M1"] = 0, ["M3"] = 48.563, ["M4"] = 0, ["M5"] = 0, ["M6"] = 0 };
			Assert.Multiple(() =>
			{
				Assert.That(a.Braces.Select(b => b.Name), Is.EqualTo(new[] { "M1", "M3", "M4", "M5", "M6" }));
				foreach (var (name, left) in expectedLeft)
				{
					Assert.That(Kn(m[name].Left), Is.EqualTo(left).Within(Tol), name + " left");
					Assert.That(Kn(m[name].Y), Is.EqualTo(expectedY[name]).Within(Tol), name + " Y");
				}
				Assert.That(Kn(m["M3"].AbsQ), Is.EqualTo(103.390).Within(Tol));
				Assert.That(m["M3"].Tension, Is.True);
				Assert.That(m["M1"].Tension, Is.False);
				Assert.That(Kn(m["M3"].K), Is.EqualTo(33.094).Within(Tol));
				Assert.That(Kn(m["M3"].X), Is.EqualTo(21.733).Within(Tol));
				Assert.That(Kn(m["M5"].X), Is.EqualTo(8.157).Within(Tol), "M5 gives all its left-over to X");
				Assert.That(Kn(m["M6"].X), Is.EqualTo(13.576).Within(Tol), "M6 gives all its left-over to X");
			});
		}

		[Test]
		public void TheNetYEqualsTheNetTransverseForce()
		{
			var a = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation;

			Assert.Multiple(() =>
			{
				Assert.That(Kn(a.NetQ), Is.EqualTo(48.563).Within(Tol));
				Assert.That(Kn(a.NetY), Is.EqualTo(48.563).Within(Tol));
			});
		}

		[Test]
		public void ThePairForcesAreTheOnesTheClassifierRowsCarry()
		{
			var (rows, _) = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>());
			var m = rows.ToDictionary(r => r.Name);

			Assert.Multiple(() =>
			{
				Assert.That(Kn(m["M3"].KComponents.Single(k => k.Partner == "M1").Q), Is.EqualTo(33.094).Within(Tol));
				Assert.That(Kn(m["M5"].KComponents.Single(k => k.Partner == "M4").Q), Is.EqualTo(4.455).Within(Tol));
				Assert.That(Kn(m["M6"].KComponents.Single(k => k.Partner == "M4").Q), Is.EqualTo(7.415).Within(Tol));
			});
		}

		[Test]
		public void AllocatingDoesNotChangeTheClassifiersRows()
		{
			var plain = KyxClassifier.Classify(Reference(), Array.Empty<BraceGap>());
			var (rows, _) = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>());

			Assert.Multiple(() =>
			{
				Assert.That(rows.Select(r => (r.Name, r.FrK, r.FrX, r.FrY)), Is.EqualTo(plain.Select(r => (r.Name, r.FrK, r.FrX, r.FrY))));
				foreach (var r in rows)
				{
					var b = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation.Braces.Single(x => x.Name == r.Name);
					Assert.That(b.K, Is.EqualTo(r.FrK * b.AbsQ).Within(1e-6), r.Name + " K");
					Assert.That(b.X, Is.EqualTo(r.FrX * b.AbsQ).Within(1e-6), r.Name + " X");
					Assert.That(b.Y, Is.EqualTo(r.FrY * b.AbsQ).Within(1e-6), r.Name + " Y");
				}
			});
		}

		[Test]
		public void ABraceWithNoTransverseForceHasAZeroRowAndNoFaceOfItsOwn()
		{
			var a = KyxClassifier.Allocate(new[] { B("A", +1, 100e3, 90), B("Z", -1, 50e3, 0) },
				Array.Empty<BraceGap>()).Allocation;

			var z = a.Braces.Single(b => b.Name == "Z");
			Assert.Multiple(() =>
			{
				Assert.That(z.AbsQ, Is.EqualTo(0.0).Within(1e-6));
				Assert.That(z.K + z.X + z.Y, Is.EqualTo(0.0).Within(1e-6));
				Assert.That(a.Faces.Select(f => f.Side), Is.EqualTo(new[] { +1 }));
				Assert.That(a.XPools, Is.Empty);
			});
		}

		[Test]
		public void AGateForcedBraceIsMarkedAndKeepsTheClassifiersShares()
		{
			// A +100 / B -90 on one face, 90 deg: K_bal 90, A's left-over is 10 = 10 % of |q|.
			var geom = new[] { B("A", +1, 100e3, 90), B("B", +1, -90e3, 90) };
			var (rows, alloc) = KyxClassifier.Allocate(geom, Array.Empty<BraceGap>(), gate: 0.15);

			var a = alloc.Braces.Single(b => b.Name == "A");
			Assert.Multiple(() =>
			{
				Assert.That(rows.Single(r => r.Name == "A").FrK, Is.EqualTo(1.0).Within(1e-12));
				Assert.That(a.K, Is.EqualTo(100e3).Within(1e-6));
				Assert.That(a.Left, Is.EqualTo(0.0).Within(1e-6));
				Assert.That(a.GateAbsorbed, Is.EqualTo(10e3).Within(1e-6));
				Assert.That(alloc.Braces.Single(b => b.Name == "B").GateAbsorbed, Is.EqualTo(0.0));
			});
		}

		[Test]
		public void WithTheDefaultGateNoBraceIsMarkedForced()
		{
			var alloc = KyxClassifier.Allocate(Reference(), Array.Empty<BraceGap>()).Allocation;

			Assert.That(alloc.Braces.Select(b => b.GateAbsorbed), Is.All.EqualTo(0.0));
		}
	}
}
