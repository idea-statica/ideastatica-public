using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Decision C4 down to the engine: a brace that is balanced across several gaps takes each
	/// partner's own gap for its Q_g, and its K resistance is the sum of share times the resistance at
	/// that gap. Chord D = 500 mm, T = 20 mm (gamma 12.5), braces d = 150 mm, t = 10 mm (beta 0.3),
	/// theta 90 deg, f_y 355 MPa, gamma_M 1.15, no chord stress (Q_f = 1).
	/// </summary>
	[TestFixture]
	public class KComponentsToEngineTests
	{
		// Hand values, Table 6-3 row K and note (b):
		//   Q_u,K = min((16 + 1.2 gamma) beta^1.2 Q_g, 40 beta^1.2 Q_g), beta^1.2 = 0.3^1.2 = 0.235801,
		//   (16 + 1.2 * 12.5) = 31 < 40, so Q_u,K = 7.30983 Q_g
		//   Q_g(g) = max(1 + 0.2 (1 - 2.8 g/D)^3, 1)
		//   g = 50 mm:  g/D 0.1, (0.72)^3 = 0.373248, Q_g = 1.0746496
		//   g = 150 mm: g/D 0.3, (0.16)^3 = 0.004096, Q_g = 1.0008192
		//   g = 250 mm: g/D 0.5, (-0.4)^3 < 0, Q_g = 1
		//   N_Rd,i = f_y T^2 / (gamma_M sin theta) * Q_u,K,i = 123478.26 N * Q_u,K,i
		//   g 50: 969.984 kN, g 150: 903.344 kN, g 250: 902.605 kN
		[Test]
		public void TheKResistanceIsTheShareWeightedSumOverTheGaps()
		{
			// 40 % across 50 mm, 60 % across 150 mm: N_Rd = 0.4 * 969.984 + 0.6 * 903.344 = 930.000 kN.
			// The single-gap shortcut g = 500 mm is deliberately different from both and must not be used.
			var inp = Joint64Input.FromKn(
				D: 500, T: 20, fyChord: 355, d: 150, t: 10, fyBrace: 355, thetaDeg: 90, g: 500,
				frK: 1.0,
				kComponents: new List<(double, double)> { (0.4, 50.0), (0.6, 150.0) },
				nSdKn: 100);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.WithinRange, Is.True, "rig: no limiting pass");
				Assert.That(r.KTerms, Has.Count.EqualTo(2));
				Assert.That(r.KTerms[0].FrK, Is.EqualTo(0.4));
				Assert.That(r.KTerms[0].GapM, Is.EqualTo(0.050).Within(1e-12));
				Assert.That(r.KTerms[0].Qg, Is.EqualTo(1.0746496).Within(1e-6), "Q_g of the 50 mm gap");
				Assert.That(r.KTerms[0].NRd / 1e3, Is.EqualTo(969.984).Within(0.01), "N_Rd of the 50 mm gap [kN]");
				Assert.That(r.KTerms[1].FrK, Is.EqualTo(0.6));
				Assert.That(r.KTerms[1].GapM, Is.EqualTo(0.150).Within(1e-12));
				Assert.That(r.KTerms[1].Qg, Is.EqualTo(1.0008192).Within(1e-6), "Q_g of the 150 mm gap");
				Assert.That(r.KTerms[1].NRd / 1e3, Is.EqualTo(903.344).Within(0.01), "N_Rd of the 150 mm gap [kN]");
				Assert.That(r.NRdWeighted / 1e3, Is.EqualTo(930.000).Within(0.01), "N_Rd weighted [kN]");
				Assert.That(r.UtilWeighted, Is.EqualTo(100.0 / 930.000).Within(1e-5), "axial term only");
			});
		}

		/// <summary>The same joint with the gaps swapped between the shares gives a different resistance: the shares really follow their gaps.</summary>
		[Test]
		public void SwappingTheGapsBetweenTheSharesMovesTheResistance()
		{
			// 60 % across 50 mm, 40 % across 150 mm: 0.6 * 969.984 + 0.4 * 903.344 = 943.328 kN
			var inp = Joint64Input.FromKn(
				D: 500, T: 20, fyChord: 355, d: 150, t: 10, fyBrace: 355, thetaDeg: 90, g: 500,
				frK: 1.0,
				kComponents: new List<(double, double)> { (0.6, 50.0), (0.4, 150.0) },
				nSdKn: 100);

			Assert.That(Norsok64Engine.CheckJoint(inp).NRdWeighted / 1e3, Is.EqualTo(943.328).Within(0.01));
		}

		[Test]
		public void AKShareWithoutAGapValueUsesAGapOfZero()
		{
			var topo = new JointTopology
			{
				Chord = new JointMemberData
				{
					Name = "M1", IsContinuous = true,
					Section = new JointSectionInfo { Name = "chord", IsCHS = true, D = 500, T = 20, Fy = 355e6 },
				},
				BracesMeta = { new BraceMeta { Name = "M2", ThetaDeg = 90, Section = new JointSectionInfo { Name = "brace", IsCHS = true, D = 150, T = 10, Fy = 355e6 } } },
				BraceForces = { new PerLoadEffect<BraceForceRow> { Id = 1, Name = "LE1", Rows = { new BraceForceRow { Name = "M2", NSd = 100e3 } } } },
				ChordStresses = { new PerLoadEffect<ChordStressRow> { Id = 1, Name = "LE1", Rows = { new ChordStressRow { Name = "M2" } } } },
				Classification =
				{
					new PerLoadEffect<KyxClass>
					{
						Id = 1, Name = "LE1",
						Rows = { new KyxClass { Name = "M2", NSd = 100e3, FrK = 1.0, KComponents = { new KComponent { Partner = "M3", GapM = null, Frac = 1.0 } } } },
					},
				},
			};

			var row = JointCheckOrchestrator.RunAll(topo).Single().Rows.Single();

			// g = 0 is inside the band -0.05 < g/D < 0.05, which interpolates halfway between
			//   Q_g(+0.05) = 1 + 0.2 (1 - 0.14)^3 = 1.1272112 and
			//   Q_g(-0.05) = 0.13 + 0.65 * (t f_yb)/(T f_yc) * sqrt(gamma) = 0.13 + 0.65 * 0.5 * 3.535534 = 1.279049
			// Q_g = 1.203130, N_Rd = 123478.26 N * 7.30983 * 1.203130 = 1085.95 kN
			Assert.Multiple(() =>
			{
				Assert.That(row.Skipped, Is.False, row.Reason);
				Assert.That(row.Engine!.KTerms, Has.Count.EqualTo(1));
				Assert.That(row.Engine.KTerms[0].GapM, Is.EqualTo(0.0));
				Assert.That(row.Engine.KTerms[0].Qg, Is.EqualTo(1.203130).Within(1e-5));
				Assert.That(row.NRdWeighted / 1e3, Is.EqualTo(1085.95).Within(0.01));
			});
		}

		// A at -200 mm, B at 0, C at +200 mm on one chord face, all theta 90, d = 150 mm: the gaps are
		// A-B 50 mm, B-C 50 mm and A-C 250 mm. A +1000 kN against B -500 kN and C -500 kN: after the
		// proportional allocation (C4) A sends 500 kN across each gap, B and C are wholly K with A.
		[Test]
		public void ABraceBalancedOverTwoGapsIsCheckedWithEachGapsOwnQg()
		{
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 20),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 150, 10, originX: -0.2),
				SyntheticJoint.Brace(3, "B", 90.0, 0.0, 150, 10, originX: 0.0),
				SyntheticJoint.Brace(4, "C", 90.0, 0.0, 150, 10, originX: 0.2),
			}, SyntheticJoint.Load(1, (2, 1000e3), (3, -500e3), (4, -500e3)));

			var rows = JointCheckOrchestrator.RunAll(topo).Single().Rows.ToDictionary(x => x.Name);
			var a = rows["A"];
			var kt = a.Engine!.KTerms.OrderBy(k => k.GapM).ToList();

			// A: 0.5 * 969.984 + 0.5 * 902.605 = 936.294 kN
			// B: K = 1 over the 50 mm gap, N_Rd 969.984 kN;  C: K = 1 over the 250 mm gap, 902.605 kN
			Assert.Multiple(() =>
			{
				Assert.That(a.Skipped, Is.False, a.Reason);
				Assert.That(a.Inputs!.FrK, Is.EqualTo(1.0).Within(1e-9));
				Assert.That(kt, Has.Count.EqualTo(2));
				Assert.That(kt[0].GapM, Is.EqualTo(0.050).Within(1e-9));
				Assert.That(kt[0].FrK, Is.EqualTo(0.5).Within(1e-9));
				Assert.That(kt[0].Qg, Is.EqualTo(1.0746496).Within(1e-6));
				Assert.That(kt[1].GapM, Is.EqualTo(0.250).Within(1e-9));
				Assert.That(kt[1].FrK, Is.EqualTo(0.5).Within(1e-9));
				Assert.That(kt[1].Qg, Is.EqualTo(1.0).Within(1e-9));
				Assert.That(a.NRdWeighted / 1e3, Is.EqualTo(936.294).Within(0.01), "A N_Rd weighted [kN]");
				Assert.That(rows["B"].NRdWeighted / 1e3, Is.EqualTo(969.984).Within(0.01), "B N_Rd [kN]");
				Assert.That(rows["C"].NRdWeighted / 1e3, Is.EqualTo(902.605).Within(0.01), "C N_Rd [kN]");
			});
		}
	}
}
