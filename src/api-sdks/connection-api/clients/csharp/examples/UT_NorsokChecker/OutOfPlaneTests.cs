using IdeaStatiCa.Api.Connection.Model;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Where the out-of-plane distance of a brace is measured from: the plane through the CHORD,
	/// not the work point and not a plane through the braces' own eccentricities.
	///
	/// Both braces leave in the same plane about the chord axis (psi = 30 deg), so the joint plane
	/// normal is n = (0, -sin 30, cos 30) = (0, -0.5, 0.8660) and lies on no global axis: a
	/// displacement along n has three non-zero global components, and in each member's own frame
	/// it has a different triple. Offsets are therefore set by decomposing ONE global vector into
	/// each member's axes, never by copying one triple to every member.
	/// </summary>
	[TestFixture]
	public class OutOfPlaneTests
	{
		private const double PsiDeg = 30.0;
		private const double OopToleranceMm = JointTopologyBuilder.OutOfPlaneOffsetMm;

		private static readonly Vec3 PlaneNormal =
			new(0, -Math.Sin(PsiDeg * Math.PI / 180.0), Math.Cos(PsiDeg * Math.PI / 180.0));

		private static JointMemberData Displaced(JointMemberData m, double alongNormalMm)
		{
			Vec3 e = PlaneNormal * (alongNormalMm / 1000.0);
			m.OffsetEx = Vec3.Dot(e, m.AxisX);
			m.OffsetEy = Vec3.Dot(e, m.AxisY);
			m.OffsetEz = Vec3.Dot(e, m.AxisZ);
			m.Origin = m.Origin + e;
			return m;
		}

		private static JointMemberData[] Members(double chordMm, double braceAMm, double braceBMm,
			ConMemberForcesInEnum forcesIn = ConMemberForcesInEnum.Node)
		{
			var members = new[]
			{
				Displaced(SyntheticJoint.Chord(500, 10), chordMm),
				Displaced(SyntheticJoint.Brace(2, "A", 60.0, PsiDeg, 100, lean: 1), braceAMm),
				Displaced(SyntheticJoint.Brace(3, "B", 60.0, PsiDeg, 100, lean: -1), braceBMm),
			};
			foreach (var m in members) m.ForcesIn = forcesIn;
			return members;
		}

		private static JointTopology Build(double chordMm, double braceAMm, double braceBMm)
			=> SyntheticJoint.Build(Members(chordMm, braceAMm, braceBMm));

		private static bool RejectedAsOutOfPlane(JointTopology t)
			=> t.Verdict.Errors.Any(e => e.Kind == GateKind.OutOfPlane);

		private static void AssertRig(JointTopology topo)
		{
			Assert.That(Math.Abs(Vec3.Dot(topo.NPlane, PlaneNormal)), Is.EqualTo(1.0).Within(1e-9),
				"rig: the fitted joint plane is the one the displacements are measured along");
		}

		// Offsets in mm along n. The chord at +20 mm with braces at +50 / +10 separates three readings:
		// from the chord |50-20| and |10-20| = 30 and 10; from the work point 50 and 10; from the mean
		// of the braces (+30) 20 and 20.
		[TestCase(0.0, 40.0, 40.0, 40.0, 40.0, 0.0, true,
			TestName = "braces off the chord plane are out of plane")]
		[TestCase(20.0, 50.0, 10.0, 30.0, 10.0, 20.0, true,
			TestName = "the distance is from the chord, not the work point or the braces' mean")]
		[TestCase(20.0, 22.0, 18.0, 2.0, 2.0, 20.0, false,
			TestName = "braces within tolerance of a displaced chord plane are assessed")]
		public void OutOfPlaneIsMeasuredFromThePlaneThroughTheChord(double chordMm, double braceAMm,
			double braceBMm, double expectedAMm, double expectedBMm, double expectedPlaneMm, bool expectRejected)
		{
			var topo = Build(chordMm, braceAMm, braceBMm);

			Assert.Multiple(() =>
			{
				AssertRig(topo);
				Assert.That(topo.BracesMeta.Single(b => b.Name == "A").OopOffsetM * 1000.0,
					Is.EqualTo(expectedAMm).Within(1e-6), "A: distance from the plane through the chord");
				Assert.That(topo.BracesMeta.Single(b => b.Name == "B").OopOffsetM * 1000.0,
					Is.EqualTo(expectedBMm).Within(1e-6), "B: distance from the plane through the chord");
				Assert.That(Math.Abs(topo.PlaneOffsetM) * 1000.0, Is.EqualTo(expectedPlaneMm).Within(1e-6),
					"the plane's own displacement is the chord's");
				Assert.That(RejectedAsOutOfPlane(topo), Is.EqualTo(expectRejected),
					$"tolerance {OopToleranceMm} mm; errors: " + string.Join(" | ", topo.Verdict.Errors));
			});
		}

		// Moving the chord by -e is the same joint as moving every brace by +e (the opposite ends of one
		// model), so the two must read the same.
		[TestCase(40.0, true, TestName = "a 40 mm displacement reads the same from either end")]
		[TestCase(-40.0, true, TestName = "a -40 mm displacement reads the same from either end")]
		[TestCase(3.0, false, TestName = "a 3 mm displacement is within tolerance from either end")]
		public void MovingTheChordReadsTheSameAsMovingTheBracesTheOtherWay(double eMm, bool expectRejected)
		{
			var bracesMoved = Build(0.0, eMm, eMm);
			var chordMoved = Build(-eMm, 0.0, 0.0);

			Assert.Multiple(() =>
			{
				AssertRig(bracesMoved);
				AssertRig(chordMoved);
				Assert.That(Math.Abs(bracesMoved.PlaneOffsetM) * 1000.0, Is.EqualTo(0.0).Within(1e-6),
					"rig: the chord stays at the work point when the braces move");
				Assert.That(Math.Abs(chordMoved.PlaneOffsetM) * 1000.0, Is.EqualTo(Math.Abs(eMm)).Within(1e-6),
					"rig: the chord carries the displacement when it moves");

				foreach (var t in new[] { bracesMoved, chordMoved })
					foreach (var bm in t.BracesMeta)
						Assert.That(bm.OopOffsetM * 1000.0, Is.EqualTo(Math.Abs(eMm)).Within(1e-6),
							$"{bm.Name}: |e| from the plane through the chord");

				Assert.That(RejectedAsOutOfPlane(bracesMoved), Is.EqualTo(expectRejected), "braces moved");
				Assert.That(RejectedAsOutOfPlane(chordMoved), Is.EqualTo(expectRejected),
					"chord moved, errors: " + string.Join(" | ", chordMoved.Verdict.Errors));
			});
		}

		private static ConLoadEffect BalancedLoad(IReadOnlyList<JointMemberData> members)
		{
			var a = members.Single(m => m.Name == "A");
			var b = members.Single(m => m.Name == "B");
			var chord = members.Single(m => m.Name == "Chord");

			// the chord section force that balances the two brace forces, in the chord's own axes
			Vec3 fBraces = a.AxisX * 100e3 + b.AxisX * 60e3;
			Vec3 fChord = -fBraces;

			ConLoadEffectMemberLoad Load(JointMemberData m, ConLoadEffectSectionLoad sl) => new()
			{
				MemberId = m.Id, Position = ConLoadEffectPositionEnum.End, SectionLoad = sl,
			};

			return new ConLoadEffect(1)
			{
				Name = "LE1",
				MemberLoadings = new List<ConLoadEffectMemberLoad>
				{
					Load(chord, new ConLoadEffectSectionLoad
					{
						N = Vec3.Dot(fChord, chord.AxisX), Vy = Vec3.Dot(fChord, chord.AxisY),
						Vz = Vec3.Dot(fChord, chord.AxisZ), My = 5e3, Mz = 2e3,
					}),
					Load(a, new ConLoadEffectSectionLoad { N = 100e3, My = 3e3, Mz = 2e3 }),
					Load(b, new ConLoadEffectSectionLoad { N = 60e3, My = -2e3, Mz = 1e3 }),
				},
			};
		}

		private static JointTopology BuildLoaded(double chordMm, double braceAMm, double braceBMm)
		{
			// Position mode, so the eccentricities really enter the node equilibrium
			var members = Members(chordMm, braceAMm, braceBMm, ConMemberForcesInEnum.Position);
			return SyntheticJoint.Build(members, BalancedLoad(members));
		}

		// A rigid displacement of the whole joint (chord and braces by the same global vector) moves
		// every lever and the plane together, so no force, stress or utilisation changes.
		[Test]
		public void ARigidShiftChangesNoForce()
		{
			var atOrigin = BuildLoaded(0.0, 0.0, 0.0);
			var shifted = BuildLoaded(40.0, 40.0, 40.0);
			var bracesOnly = BuildLoaded(0.0, 40.0, 40.0);

			var eq0 = atOrigin.Equilibrium.Single();
			var eqShifted = shifted.Equilibrium.Single();
			var eqBracesOnly = bracesOnly.Equilibrium.Single();

			Assert.Multiple(() =>
			{
				AssertRig(shifted);
				Assert.That(Math.Abs(shifted.PlaneOffsetM) * 1000.0, Is.EqualTo(40.0).Within(1e-6),
					"rig: the joint really is displaced");
				Assert.That(shifted.BracesMeta.Select(b => b.OopOffsetM), Is.All.EqualTo(0.0).Within(1e-12),
					"rig: and it is assessed");
				Assert.That(eq0.SumF.Norm, Is.LessThan(1e-6), "rig: the loads balance in force");
				Assert.That(atOrigin.BraceForces.Single().Rows.Select(r => Math.Abs(r.Mip)),
					Is.All.GreaterThan(100.0), "rig: the brace moments are not zero");
				Assert.That(atOrigin.JointChecks.Single().Rows.Where(r => !r.Skipped).Count(),
					Is.EqualTo(2), "rig: both braces are checked");

				// the control: displacing only the braces is NOT rigid, and the node residual moves
				Assert.That((eqBracesOnly.SumM - eq0.SumM).Norm, Is.GreaterThan(100.0),
					"control: the node moment residual responds to a non-rigid shift");

				Assert.That(eqShifted.SumF.Norm, Is.EqualTo(eq0.SumF.Norm).Within(1e-6), "residual force");
				Assert.That(eqShifted.SumM.Norm, Is.EqualTo(eq0.SumM.Norm).Within(1e-6), "residual moment");

				for (int i = 0; i < 2; i++)
				{
					var (b0, b1) = (atOrigin.BraceForces[0].Rows[i], shifted.BraceForces[0].Rows[i]);
					Assert.That(b1.NSd, Is.EqualTo(b0.NSd).Within(1e-6), $"{b0.Name} N_Sd");
					Assert.That(b1.Mip, Is.EqualTo(b0.Mip).Within(1e-6), $"{b0.Name} M_ip");
					Assert.That(b1.Mop, Is.EqualTo(b0.Mop).Within(1e-6), $"{b0.Name} M_op");
					Assert.That(b1.Vip, Is.EqualTo(b0.Vip).Within(1e-6), $"{b0.Name} V_ip");
					Assert.That(b1.Vop, Is.EqualTo(b0.Vop).Within(1e-6), $"{b0.Name} V_op");

					var (s0, s1) = (atOrigin.ChordStresses[0].Rows[i], shifted.ChordStresses[0].Rows[i]);
					Assert.That(s1.SigmaA, Is.EqualTo(s0.SigmaA).Within(1.0), $"{s0.Name} sigma_a");
					Assert.That(s1.SigmaMy, Is.EqualTo(s0.SigmaMy).Within(1.0), $"{s0.Name} sigma_my");
					Assert.That(s1.SigmaMz, Is.EqualTo(s0.SigmaMz).Within(1.0), $"{s0.Name} sigma_mz");

					var (k0, k1) = (atOrigin.Classification[0].Rows[i], shifted.Classification[0].Rows[i]);
					Assert.That(k1.FrK, Is.EqualTo(k0.FrK).Within(1e-9), $"{k0.Name} frK");
					Assert.That(k1.FrX, Is.EqualTo(k0.FrX).Within(1e-9), $"{k0.Name} frX");
					Assert.That(k1.FrY, Is.EqualTo(k0.FrY).Within(1e-9), $"{k0.Name} frY");

					var (j0, j1) = (atOrigin.JointChecks[0].Rows[i], shifted.JointChecks[0].Rows[i]);
					Assert.That(j1.Skipped, Is.EqualTo(j0.Skipped), $"{j0.Name} skipped");
					Assert.That(j1.Util, Is.EqualTo(j0.Util).Within(1e-9), $"{j0.Name} utilisation");
				}
			});
		}
	}
}
