using IdeaStatiCa.Api.Connection.Model;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Synthetic joints with a hand-computed answer. The chord runs along global X through the
	/// node; a brace is described by its true angle theta to the chord axis and by psi, the angle
	/// of its own plane about the chord axis (psi = 0 is the XY plane, +Y side).
	/// </summary>
	internal static class SyntheticJoint
	{
		private const double Deg = Math.PI / 180.0;

		public static JointSectionInfo Tube(string name, double dMm, double tMm) => new()
		{
			Name = name, TypeName = "RolledCHS", IsCHS = true, D = dMm, T = tMm, Fy = 355e6, Fu = 490e6,
		};

		public static JointMemberData Chord(double dMm = 500.0, double tMm = 10.0) => new()
		{
			Id = 1, Name = "Chord", IsContinuous = true,
			AxisX = new Vec3(1, 0, 0), AxisY = new Vec3(0, 1, 0), AxisZ = new Vec3(0, 0, 1),
			Origin = Vec3.Zero, Section = Tube("Chord", dMm, tMm),
		};

		/// <summary>
		/// A brace leaving the node along (lean * cos theta, sin theta * cos psi, sin theta * sin psi);
		/// lean = +1 leans towards +X, -1 towards -X. <paramref name="originX"/> shifts its axis
		/// along the chord (metres).
		/// </summary>
		public static JointMemberData Brace(int id, string name, double thetaDeg, double psiDeg, double dMm,
			double tMm = 5.0, int lean = 1, double originX = 0.0)
			=> Brace(id, name, new Vec3(lean * Math.Cos(thetaDeg * Deg),
				Math.Sin(thetaDeg * Deg) * Math.Cos(psiDeg * Deg),
				Math.Sin(thetaDeg * Deg) * Math.Sin(psiDeg * Deg)), dMm, tMm, originX);

		public static JointMemberData Brace(int id, string name, Vec3 direction, double dMm,
			double tMm = 5.0, double originX = 0.0)
		{
			Vec3 ax = direction.Unit();
			Vec3 ay = Vec3.Cross(new Vec3(0, 0, 1), ax);
			ay = ay.Norm < 1e-9 ? new Vec3(0, 1, 0) : ay.Unit();
			Vec3 az = Vec3.Cross(ax, ay).Unit();
			return new JointMemberData
			{
				Id = id, Name = name, IsContinuous = false, ConnectedBy = ConMemberConnectedByEnum.Begin,
				AxisX = ax, AxisY = ay, AxisZ = az, Origin = new Vec3(originX, 0, 0),
				Section = Tube(name, dMm, tMm),
			};
		}

		/// <summary>A load effect with one axial force (N, + tension) per member id.</summary>
		public static ConLoadEffect Load(int id, params (int MemberId, double N)[] forces) => new(id)
		{
			Name = $"LE{id}",
			MemberLoadings = forces.Select(f => new ConLoadEffectMemberLoad
			{
				MemberId = f.MemberId,
				Position = ConLoadEffectPositionEnum.End,
				SectionLoad = new ConLoadEffectSectionLoad { N = f.N },
			}).ToList(),
		};

		public static JointTopology Build(IReadOnlyList<JointMemberData> members, params ConLoadEffect[] loads)
			=> new JointTopologyBuilder(log: _ => { }).Build(members, loads.Length == 0 ? null : loads);
	}

	[TestFixture]
	public class TopologyDecisionTests
	{
		private static readonly GateKind[] RangeKinds =
			{ GateKind.BetaOutside, GateKind.ThetaOutside, GateKind.GammaOutside };

		private static IEnumerable<GateKind> RangeWarnings(JointTopology topo)
			=> topo.Verdict.Warnings.Select(w => w.Kind).Where(k => RangeKinds.Contains(k));

		// F7: a value ON a validity limit is in range, so the warning agrees with the engine.
		[Test]
		public void TheRangeWarningsAcceptTheLimitsThemselves()
		{
			// theta 30 deg read back from acos(ex . bx) is 29.999999999999993 deg; beta = 100/500 = 0.2;
			// gamma = 500 / (2 * 5) = 50.
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 5),
				SyntheticJoint.Brace(2, "B", 30.0, 0.0, 100),
			});

			Assert.Multiple(() =>
			{
				Assert.That(topo.BracesMeta[0].ThetaDeg, Is.LessThan(30.0).And.GreaterThan(30.0 - 1e-9),
					"rig: theta really is just below 30 deg");
				Assert.That(topo.BracesMeta[0].Beta, Is.EqualTo(0.2));
				Assert.That(RangeWarnings(topo), Is.Empty);
			});
		}

		[Test]
		public void TheRangeWarningsStillFireJustOutsideTheLimits()
		{
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 500.0 / 102.0),
				SyntheticJoint.Brace(2, "B", 29.9, 0.0, 95),
			});

			Assert.That(RangeWarnings(topo), Is.EquivalentTo(RangeKinds));
		}

		// F4: the 15 deg rule of 6.4.2 is the angle between brace PLANES about the chord axis. For braces
		// leaving along (lean cos t, sin t cos psi, sin t sin psi) the plane normal is (0, -sin psi, cos psi),
		// so two braces' planes are |psi_i - psi_j| apart (folded to 0-90 deg, a plane has no sense).
		private static JointTopology TwoBraces(double psiA, double psiB, double thetaDeg = 45.0)
			=> SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", thetaDeg, psiA, 100, lean: 1),
				SyntheticJoint.Brace(3, "B", thetaDeg, psiB, 100, lean: -1),
			});

		private static GateMessage? PlaneMessage(TopologyVerdict v, GateKind kind)
			=> v.Errors.Concat(v.Warnings).FirstOrDefault(m => m.Kind == kind);

		// F6: the gap is measured along the chord axis, between the toes of two braces, each taken in its
		// OWN plane with its true theta: landing x = x0 + R cot(theta), toes = landing -/+ d / (2 sin theta).
		// Chord D = 500 (R = 250 mm), braces d = 100 mm.
		[TestCase(0.0, 0.0, TestName = "planar joint")]
		[TestCase(-5.0, 5.0, TestName = "planes 10 deg apart")]
		[TestCase(3.0, -2.0, TestName = "planes 5 deg apart, other sense")]
		public void TheGapBetweenTwoBracesIsAlongTheChordWhateverTheirPlanes(double psiA, double psiB)
		{
			var topo = TwoBraces(psiA, psiB);

			// A: landing +250, B: landing -250 (cot 45 = 1), half foot 100 / (2 sin 45) = 70.7107
			// gap = (250 - 70.7107) - (-250 + 70.7107) = 500 - 141.4214 = 358.5786 mm
			Assert.That(topo.Gaps, Has.Count.EqualTo(1));
			Assert.That(topo.Gaps[0].GapM * 1000.0, Is.EqualTo(358.5786437627).Within(1e-6));
		}

		[Test]
		public void TheGapOfAMultiplanarPairUsesEachBracesTrueThetaAndOffset()
		{
			// A: theta 60, +X lean, plane +4 deg, axis shifted +20 mm along the chord
			//    landing = 20 + 250 / tan 60 = 164.3376, half foot = 100 / (2 sin 60) = 57.7350
			//    near toe = 106.6025
			// B: theta 45, -X lean, plane -4 deg, axis shifted -10 mm
			//    landing = -10 - 250 = -260, half foot = 70.7107, near toe = -189.2893
			// gap = 106.6025 - (-189.2893) = 295.8919 mm
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 60.0, 4.0, 100, lean: 1, originX: 0.020),
				SyntheticJoint.Brace(3, "B", 45.0, -4.0, 100, lean: -1, originX: -0.010),
			});

			Assert.That(topo.Gaps, Has.Count.EqualTo(1));
			Assert.That(topo.Gaps[0].GapM * 1000.0, Is.EqualTo(295.8918622598).Within(1e-6));
		}

		[Test]
		public void TheGapOfAMultiplanarPairResolvesTheEccentricityAcrossTheChord()
		{
			// The axis of each brace lies in its plane at distance e from the chord axis across the chord
			// (A +30 mm, B -20 mm along the across-the-chord direction); it reaches the chord surface
			// (R = 250 mm) at x = x0 + (R - e) cot(theta).
			// A: theta 60, +X lean, plane +4 deg, x0 +20 mm, e +30 mm
			//    landing = 20 + (250 - 30) / tan 60 = 147.0171, half foot 57.7350, near toe = 89.2820
			// B: theta 45, -X lean, plane -4 deg, x0 -10 mm, e -20 mm
			//    landing = -10 - (250 + 20) = -280, half foot 70.7107, near toe = -209.2893
			// gap = 89.2820 - (-209.2893) = 298.5714 mm; without the eccentricities it would be 295.8919 mm
			var a = SyntheticJoint.Brace(2, "A", 60.0, 4.0, 100, lean: 1);
			var b = SyntheticJoint.Brace(3, "B", 45.0, -4.0, 100, lean: -1);
			Vec3 AcrossChord(JointMemberData m)
			{
				Vec3 perp = m.AxisX - new Vec3(1, 0, 0) * m.AxisX.X;
				return perp.Unit();
			}
			a.Origin = new Vec3(0.020, 0, 0) + AcrossChord(a) * 0.030;
			b.Origin = new Vec3(-0.010, 0, 0) + AcrossChord(b) * -0.020;

			var topo = SyntheticJoint.Build(new[] { SyntheticJoint.Chord(500, 10), a, b });

			Assert.Multiple(() =>
			{
				Assert.That(topo.Gaps, Has.Count.EqualTo(1));
				Assert.That(topo.Gaps[0].GapM * 1000.0, Is.EqualTo(298.5713541841).Within(1e-6));
			});
		}

		// Gap notes (decisions f and g). Two braces at theta 90 deg on one chord face (D = 500 mm, d = 100 mm)
		// have the gap g = 2 s - d for axes shifted +-s along the chord, so s = (g + 100 mm) / 2.
		private static JointTopology TwoParallelBraces(double gapMm, double nA, double nB)
		{
			double s = (gapMm + 100.0) / 2000.0;
			return SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 100, originX: -s),
				SyntheticJoint.Brace(3, "B", 90.0, 0.0, 100, originX: s),
			}, SyntheticJoint.Load(1, (2, nA), (3, nB)));
		}

		[TestCase(49.0, GateKind.KGapSmall)]
		[TestCase(0.0, GateKind.KGapSmall)]
		[TestCase(50.0, null)]
		[TestCase(60.0, null)]
		[TestCase(500.0, null)]
		[TestCase(501.0, GateKind.KGapLarge)]
		public void AKGapOutsideFiftyMillimetresToDGetsANote(double gapMm, GateKind? expected)
		{
			var topo = TwoParallelBraces(gapMm, 100e3, -100e3);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Gaps[0].GapM * 1000.0, Is.EqualTo(gapMm).Within(1e-9), "rig: the gap built");
				Assert.That(topo.Classification[0].Rows[0].FrK, Is.EqualTo(1.0).Within(1e-9), "rig: it carries K");
				Assert.That(topo.Verdict.Notes.Select(n => n.Kind),
					Is.EqualTo(expected is GateKind k ? new[] { k } : Array.Empty<GateKind>()));
			});
		}

		[Test]
		public void TheSmallGapNoteSaysWhatItMeansAndNamesTheValue()
		{
			var note = TwoParallelBraces(49.0, 100e3, -100e3).Verdict.Notes.Single();

			Assert.Multiple(() =>
			{
				Assert.That(new[] { note.Member, note.Partner }, Is.EquivalentTo(new[] { "A", "B" }));
				Assert.That(note.Value, Is.EqualTo(0.049).Within(1e-12));
				Assert.That(note.Clause, Is.EqualTo("6.4.1"));
				Assert.That(note.Render(), Does.Contain("K gap g = 49.0 mm < 50 mm")
					.And.Contain("below the recommended minimum for simple K joints")
					.And.Contain("The check is unaffected."));
			});
		}

		[Test]
		public void TheLargeGapNoteSaysTheKResistanceCouldRevertToY()
		{
			var note = TwoParallelBraces(501.0, 100e3, -100e3).Verdict.Notes.Single();

			Assert.Multiple(() =>
			{
				Assert.That(note.Value, Is.EqualTo(0.501).Within(1e-12));
				Assert.That(note.Limit, Is.EqualTo(0.5).Within(1e-12), "D of the chord");
				Assert.That(note.Render(), Does.Contain("K gap g = 501.0 mm > D = 500.0 mm")
					.And.Contain("could revert to that of a Y joint (Comm. 6.4.2)")
					.And.Contain("The check keeps K with Q_g."));
			});
		}

		[Test]
		public void ANoteDoesNotChangeTheVerdictOrCountAsAWarning()
		{
			var withNote = TwoParallelBraces(30.0, 100e3, -100e3);
			var without = TwoParallelBraces(60.0, 100e3, -100e3);

			Assert.Multiple(() =>
			{
				Assert.That(withNote.Verdict.Notes, Has.Count.EqualTo(1));
				Assert.That(without.Verdict.Notes, Is.Empty);
				Assert.That(withNote.Verdict.Status, Is.EqualTo(without.Verdict.Status));
				Assert.That(withNote.Verdict.Warnings, Has.Count.EqualTo(without.Verdict.Warnings.Count));
				Assert.That(withNote.Verdict.Errors, Has.Count.EqualTo(without.Verdict.Errors.Count));
			});
		}

		[Test]
		public void ANoteIsNotPublishedAsAWarningResult()
		{
			var topo = TwoParallelBraces(30.0, 100e3, -100e3);
			var runner = new NorsokChecker.Services.NorsokCheckRunner(null!, Guid.Empty, _ => { });
			var results = new List<NorsokChecker.Models.NorsokFormulaResult>();
			JointTopology? built = null;

			bool assessed = runner.EvaluateJointChecksFromTopology(topo.Chord == null ? new List<JointMemberData>()
				: new[] { topo.Chord }.Concat(topo.Braces).ToList(),
				new List<ConLoadEffect> { SyntheticJoint.Load(1, (2, 100e3), (3, -100e3)) }, results,
				topology: t => built = t);

			Assert.Multiple(() =>
			{
				Assert.That(assessed, Is.True, "rig: the joint was checked");
				Assert.That(built!.Verdict.Notes.Select(n => n.Kind), Is.EqualTo(new[] { GateKind.KGapSmall }),
					"rig: the topology the runner built carries the note");
				Assert.That(results.Select(r => r.Subject), Is.EquivalentTo(new[] { "Tubular Joint — A", "Tubular Joint — B" }),
					"rig: the runner published the brace cards");
				Assert.That(results.Where(r => r.Gate is { Kind: GateKind.KGapSmall or GateKind.KGapLarge }), Is.Empty);
			});
		}

		[Test]
		public void AGapWithoutAKShareGetsNoNote()
		{
			// both braces in tension: nothing balances, no K, so the 30 mm gap is not a K gap
			var topo = TwoParallelBraces(30.0, 100e3, 100e3);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Classification[0].Rows.Select(r => r.FrK), Has.All.EqualTo(0.0));
				Assert.That(topo.Verdict.Notes, Is.Empty);
			});
		}

		[Test]
		public void AnOverlapStaysAnErrorAndGetsNoNote()
		{
			var topo = TwoParallelBraces(-20.0, 100e3, -100e3);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Status, Is.EqualTo("ERROR"));
				Assert.That(topo.Verdict.Errors.Select(e => e.Kind), Does.Contain(GateKind.Overlap));
				Assert.That(topo.Verdict.Notes, Is.Empty);
			});
		}

		// A at -350, B at 0, C at +350 mm, all theta 90 on one face: gaps A-B and B-C 250 mm, A-C 600 mm (> D).
		private static JointTopology ThreeBraces(double nA, double nB, double nC, params ConLoadEffect[] more)
			=> SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 100, originX: -0.35),
				SyntheticJoint.Brace(3, "B", 90.0, 0.0, 100, originX: 0.0),
				SyntheticJoint.Brace(4, "C", 90.0, 0.0, 100, originX: 0.35),
			}, new[] { SyntheticJoint.Load(1, (2, nA), (3, nB), (4, nC)) }.Concat(more).ToArray());

		[Test]
		public void AFarGapThatCarriesPartOfTheKGetsTheLargeGapNote()
		{
			// A +1000 against B -500 and C -500: after the proportional allocation A sends 500 across
			// the near gap and 500 across the far one, which is 600 mm > D = 500 mm
			var topo = ThreeBraces(1000e3, -500e3, -500e3);

			var kOfA = topo.Classification[0].Rows.First(r => r.Name == "A").KComponents;
			Assert.Multiple(() =>
			{
				Assert.That(kOfA.Select(k => k.Partner), Is.EquivalentTo(new[] { "B", "C" }), "rig: A is balanced by both");
				var note = topo.Verdict.Notes.Single();
				Assert.That(note.Kind, Is.EqualTo(GateKind.KGapLarge));
				Assert.That(new[] { note.Member, note.Partner }, Is.EquivalentTo(new[] { "A", "C" }));
				Assert.That(note.Value, Is.EqualTo(0.6).Within(1e-12));
			});
		}

		[Test]
		public void AFarGapWithoutAKShareGetsNoNote()
		{
			// A and C both in tension against B: A-C is 600 mm but no K passes across it
			var topo = ThreeBraces(1000e3, -2000e3, 1000e3);

			Assert.That(topo.Verdict.Notes, Is.Empty);
		}

		[Test]
		public void AGapNoteIsGivenOncePerBracePairNotPerLoadCase()
		{
			var topo = ThreeBraces(1000e3, -500e3, -500e3, SyntheticJoint.Load(2, (2, 600e3), (3, -300e3), (4, -300e3)));

			Assert.That(topo.Classification, Has.Count.EqualTo(2));
			Assert.That(topo.Verdict.Notes, Has.Count.EqualTo(1));
		}

		// Planes psi 0, 8, 4, 16 deg: the adjacent pairs of the list are 8, 4 and 12 deg apart and so are the
		// neighbours once sorted (4, 4, 8): only the pair at 0 and 16 deg, neither adjacent in the list nor
		// in the sorted order, is over the 15 deg limit.
		[TestCase(0.0, 8.0, 4.0, 16.0, "A", "D", TestName = "the widest pair is the first and the last")]
		[TestCase(16.0, 4.0, 8.0, 0.0, "A", "D", TestName = "the same planes in the reverse order")]
		public void ThePlaneAngleIsCheckedOverAllPairsNotOnlyNeighbours(
			double psiA, double psiB, double psiC, double psiD, string widestA, string widestB)
		{
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 45.0, psiA, 100, originX: -1.5),
				SyntheticJoint.Brace(3, "B", 45.0, psiB, 100, originX: -0.5),
				SyntheticJoint.Brace(4, "C", 45.0, psiC, 100, originX: 0.5),
				SyntheticJoint.Brace(5, "D", 45.0, psiD, 100, originX: 1.5),
			});
			var err = PlaneMessage(topo.Verdict, GateKind.OffPlaneError);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Errors.Select(e => e.Kind), Is.EqualTo(new[] { GateKind.OffPlaneError }),
					"nothing else is wrong with this joint");
				Assert.That(topo.Verdict.Status, Is.EqualTo("ERROR"));
				Assert.That(err!.Value, Is.EqualTo(16.0).Within(1e-9));
				Assert.That(new[] { err.Member, err.Partner }, Is.EquivalentTo(new[] { widestA, widestB }));
			});
		}

		[Test]
		public void BracePlanesTenDegreesApartAreAssessedWithAWarning()
		{
			var topo = TwoBraces(-5.0, 5.0);
			var warn = PlaneMessage(topo.Verdict, GateKind.OffPlaneWarn);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Errors, Is.Empty, "assessed");
				Assert.That(topo.Verdict.Status, Is.EqualTo("WARNING"));
				Assert.That(warn, Is.Not.Null, "the 5 deg warning");
				Assert.That(warn!.Value, Is.EqualTo(10.0).Within(1e-9));
				Assert.That(new[] { warn.Member, warn.Partner }, Is.EquivalentTo(new[] { "A", "B" }));
				Assert.That(warn.Render(), Does.Contain("angle between brace planes"));
			});
		}

		[Test]
		public void BracePlanesThirtyDegreesApartAreNotAssessed()
		{
			var topo = TwoBraces(-15.0, 15.0);
			var err = PlaneMessage(topo.Verdict, GateKind.OffPlaneError);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Status, Is.EqualTo("ERROR"));
				Assert.That(err, Is.Not.Null, "the 15 deg gate");
				Assert.That(err!.Value, Is.EqualTo(30.0).Within(1e-9));
				Assert.That(new[] { err.Member, err.Partner }, Is.EquivalentTo(new[] { "A", "B" }));
				Assert.That(err.Render(), Does.Contain("angle between brace planes").And.Contain("30.0"));
			});
		}

		[Test]
		public void BracesOnOppositeSidesInOnePlaneAreZeroApart()
		{
			// psi 0 and 180: opposite chord faces, the same plane
			var topo = TwoBraces(0.0, 180.0);

			Assert.Multiple(() =>
			{
				Assert.That(topo.WidestPlanePair!.Deg, Is.EqualTo(0.0).Within(1e-6));
				Assert.That(topo.BracesMeta.Select(b => b.CoplanarDevDeg), Has.All.EqualTo(0.0).Within(1e-6));
				Assert.That(topo.Verdict.Status, Is.EqualTo("OK"));
			});
		}

		[Test]
		public void BracesOnOppositeSidesWithPlanesTenDegreesApartAreCounted()
		{
			// psi 0 and 170: the second brace points to the other chord face and its plane is 10 deg off
			var topo = TwoBraces(0.0, 170.0);

			Assert.Multiple(() =>
			{
				Assert.That(topo.WidestPlanePair!.Deg, Is.EqualTo(10.0).Within(1e-9));
				Assert.That(PlaneMessage(topo.Verdict, GateKind.OffPlaneWarn), Is.Not.Null);
				Assert.That(topo.Verdict.Errors, Is.Empty);
			});
		}

		[Test]
		public void OnePairOverFifteenDegreesAmongThreeBracesIsNotAssessed()
		{
			// psi 0, 10, 20: A-B and B-C are 10 apart, only A-C (20) is over the limit
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 45.0, 0.0, 100, originX: -1.0),
				SyntheticJoint.Brace(3, "B", 45.0, 10.0, 100, originX: 0.0),
				SyntheticJoint.Brace(4, "C", 45.0, 20.0, 100, originX: 1.0),
			});
			var err = PlaneMessage(topo.Verdict, GateKind.OffPlaneError);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Errors.Select(e => e.Kind), Is.EqualTo(new[] { GateKind.OffPlaneError }),
					"nothing else is wrong with this joint");
				Assert.That(err!.Value, Is.EqualTo(20.0).Within(1e-9));
				Assert.That(new[] { err.Member, err.Partner }, Is.EquivalentTo(new[] { "A", "C" }));
				Assert.That(topo.BracesMeta.Select(b => b.CoplanarDevDeg),
					Is.EqualTo(new[] { 20.0, 10.0, 20.0 }).Within(1e-9));
			});
		}
	}
}
