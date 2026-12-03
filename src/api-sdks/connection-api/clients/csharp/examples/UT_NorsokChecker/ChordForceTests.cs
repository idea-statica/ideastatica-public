using IdeaStatiCa.Api.Connection.Model;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The chord force at a brace footprint (N-004 §6.4.3.4: the average of the chord loads on either
	/// side of the intersection) — decisions F1, F2 and F1-open.
	///
	/// IDEA member loadings are actions ON THE NODE in the member's local axes: +N at Begin is
	/// compression of the chord, +N at End is tension. The internal force through the node is
	/// therefore (End - Begin)/2, and a chord end without a loading counts as zero (divisor 2).
	///
	/// Provenance: the numbers in the quick_test and one_end cases are hand-copied from the raw v5
	/// responses recorded from service 26.1.0.5973 (TestData/recorded/frc/ for one_end, whose JSON is
	/// not read at test time). The quick_test recording is also replayed in full, through the topology
	/// builder, by RecordedChordStressTests. Every expected value below is derived by hand in its comment.
	/// </summary>
	[TestFixture]
	public class ChordForceTests
	{
		// quick_test.ideaCon: chord M1 CHS168.3/5.0, continuous, along global X; brace M2 CHS114.3/5.0
		// at 45 deg on top (+Z), connectedBy Begin. Chord frame = global frame.
		private static JointMemberData QuickChord() => new()
		{
			Id = 1, Name = "M1", IsContinuous = true,
			AxisX = new Vec3(1, 0, 0), AxisY = new Vec3(0, 1, 0), AxisZ = new Vec3(0, 0, 1),
			Section = new JointSectionInfo { D = 168.3, T = 5.0, IsCHS = true },
		};

		private static JointMemberData QuickBrace() => new()
		{
			Id = 2, Name = "M2", IsContinuous = false, ConnectedBy = ConMemberConnectedByEnum.Begin,
			AxisX = new Vec3(0.7071067811865476, 0, 0.7071067811865476),
			AxisY = new Vec3(0, 1, 0),
			AxisZ = new Vec3(-0.7071067811865476, 0, 0.7071067811865476),
		};

		private static ConLoadEffectMemberLoad Load(int memberId, ConLoadEffectPositionEnum pos,
			double n, double vy, double vz, double mx, double my, double mz) => new()
		{
			MemberId = memberId, Position = pos,
			SectionLoad = new ConLoadEffectSectionLoad { N = n, Vy = vy, Vz = vz, Mx = mx, My = my, Mz = mz },
		};

		private static ConLoadEffect Le(params ConLoadEffectMemberLoad[] loads) =>
			new() { MemberLoadings = loads.ToList() };

		private static void AssertVec(Vec3 expected, Vec3 actual, double tol = 1e-6)
		{
			Assert.That(actual.X, Is.EqualTo(expected.X).Within(tol), "x");
			Assert.That(actual.Y, Is.EqualTo(expected.Y).Within(tol), "y");
			Assert.That(actual.Z, Is.EqualTo(expected.Z).Within(tol), "z");
		}

		/// <summary>quick_test LE1: chord End n = +10000 (tension), Begin n = -17100 (also tension).</summary>
		private static ConLoadEffect QuickLe1() => Le(
			Load(1, ConLoadEffectPositionEnum.End, 10000, 0, -7100, 0, 0, 0),
			Load(1, ConLoadEffectPositionEnum.Begin, -17100, 0, 0, 0, 0, 0),
			Load(2, ConLoadEffectPositionEnum.End, 10000, 0, 0, 0, 0, 0));

		/// <summary>quick_test LE2: as LE1 plus chord My = -100 kN*m at End and +100 kN*m at Begin.</summary>
		private static ConLoadEffect QuickLe2() => Le(
			Load(1, ConLoadEffectPositionEnum.End, 10000, 0, -7100, 0, -100000, 0),
			Load(1, ConLoadEffectPositionEnum.Begin, -17100, 0, 0, 0, 100000, 0),
			Load(2, ConLoadEffectPositionEnum.End, 10000, 0, 0, 0, 0, 0));

		[Test]
		public void QuickTestLe1_AxialAverageIsTheMeanOfTheTwoTensions()
		{
			// Hand: End +10000 N is tension 10000; Begin -17100 N is tension 17100 (+N at Begin = compression).
			// Internal N = (10000 - (-17100))/2 = 13550 N tension. The old average gave (10000 - 17100)/2 = -3550.
			// Vz: (-7100 - 0)/2 = -3550 N.
			var (f, m, _) = JointForceResolver.ChordAvgLoad(QuickChord(), QuickLe1());
			AssertVec(new Vec3(13550, 0, -3550), f);
			AssertVec(Vec3.Zero, m);
		}

		[Test]
		public void QuickTestLe1_SigmaAIsTheTensionOver_A()
		{
			// Hand: D = 0.1683 m, t = 0.005 m, d_i = 0.1583 m.
			// A = pi/4 (0.1683^2 - 0.1583^2) = pi/4 * 0.003266 = 2.5652e-3 m^2.
			// sigma_a = 13550 / 2.5652e-3 = 5.2826 MPa, tension positive.
			var ex = new Vec3(1, 0, 0);
			var nb = new Vec3(0, -1, 0);
			var (f, m, _) = JointForceResolver.ChordAvgLoad(QuickChord(), QuickLe1());
			var st = JointForceResolver.ChordStressAtBrace(f, m, ex, QuickChord().Section, nb, 1);
			Assert.That(st.NChord, Is.EqualTo(13550).Within(1e-6));
			Assert.That(st.SigmaA / 1e6, Is.EqualTo(5.2826).Within(0.005));
		}

		[Test]
		public void QuickTestLe2_ChordSidesAreTheInternalForcesThroughTheNode()
		{
			// Begin is negated: Begin n -17100 -> +17100, my +100000 -> -100000. End is as stored.
			var sides = JointForceResolver.ChordSideLoads(QuickChord(), QuickLe2());
			Assert.That(sides, Has.Count.EqualTo(2));
			var end = sides.Single(s => s.Label == "End");
			var begin = sides.Single(s => s.Label == "Begin");
			AssertVec(new Vec3(10000, 0, -7100), end.F);
			AssertVec(new Vec3(0, -100000, 0), end.M);
			AssertVec(new Vec3(17100, 0, 0), begin.F);
			AssertVec(new Vec3(0, -100000, 0), begin.M);
		}

		[Test]
		public void QuickTestLe2_SigmaMyAtTheBraceFootprintIsPlus983MPa()
		{
			// Hand: internal My = (End - Begin)/2 = (-100000 - 100000)/2 = -100000 N*m.
			// Brace M2 leaves along (1,0,1)/sqrt2, chord ex = (1,0,0): n_b = unit(ex x bx) = (0,-1,0).
			// M_ip = M . n_b = (0,-100000,0) . (0,-1,0) = +100000 N*m. Brace on top: side = +1.
			// R = 0.08415 m, I = pi/64 (0.1683^4 - 0.1583^4) = 8.5585e-6 m^4.
			// sigma_my = M_ip * side * R / I = 100000 * 0.08415 / 8.5585e-6 = +983.2 MPa (compression positive).
			// F1 alone would give -983 MPa, the code before F1 and F2 gave 0.
			var chord = QuickChord();
			var ex = new Vec3(1, 0, 0);
			var (_, nb) = JointForceResolver.BraceSubplaneNormal(QuickBrace(), ex, new Vec3(0, -1, 0));
			AssertVec(new Vec3(0, -1, 0), nb);

			var le = QuickLe2();
			var (f, m, _) = JointForceResolver.ChordAvgLoad(chord, le);
			var sides = JointForceResolver.ChordSideLoads(chord, le);
			var st = JointForceResolver.ChordStressAtBrace(f, m, ex, chord.Section, nb, 1, sides);

			Assert.That(st.MipChord, Is.EqualTo(100000).Within(1e-6));
			Assert.That(st.SigmaMy / 1e6, Is.EqualTo(983.24).Within(0.5));
			Assert.That(st.NChord, Is.EqualTo(13550).Within(1e-6));
		}

		[Test]
		public void SigmaMy_IsCompressionPositiveAtTheFootprint_ForTheAverageGivenDirectly()
		{
			// Isolates F2 from F1: M_avg = (0,-100000,0) is handed in, no averaging involved.
			// M_ip = +100000 N*m, side +1 -> +983.2 MPa; side -1 (brace below) flips the footprint -> -983.2 MPa.
			var ex = new Vec3(1, 0, 0);
			var nb = new Vec3(0, -1, 0);
			var sec = QuickChord().Section;
			var top = JointForceResolver.ChordStressAtBrace(Vec3.Zero, new Vec3(0, -100000, 0), ex, sec, nb, 1);
			var bottom = JointForceResolver.ChordStressAtBrace(Vec3.Zero, new Vec3(0, -100000, 0), ex, sec, nb, -1);
			Assert.That(top.SigmaMy / 1e6, Is.EqualTo(983.24).Within(0.5));
			Assert.That(bottom.SigmaMy / 1e6, Is.EqualTo(-983.24).Within(0.5));
		}

		[Test]
		public void OneEnd_BeginAllZero_AverageIsHalfOfEnd_AllSixComponents()
		{
			// Hand (global frame): End n=1000, vy=2000, vz=3000, mx=400, my=500, mz=600; Begin all zero.
			// (End - 0)/2: F = (500, 1000, 1500), M = (200, 250, 300).
			var le = Le(
				Load(1, ConLoadEffectPositionEnum.End, 1000, 2000, 3000, 400, 500, 600),
				Load(1, ConLoadEffectPositionEnum.Begin, 0, 0, 0, 0, 0, 0));
			var (f, m, _) = JointForceResolver.ChordAvgLoad(QuickChord(), le);
			AssertVec(new Vec3(500, 1000, 1500), f);
			AssertVec(new Vec3(200, 250, 300), m);
		}

		[Test]
		public void OneEnd_TheBeginLoadingAbsent_IsTakenAsZero_NotAveragedOverTheOneFound()
		{
			// F1-open: the divisor is always 2. The same End loading with no Begin entry at all.
			var le = Le(Load(1, ConLoadEffectPositionEnum.End, 1000, 2000, 3000, 400, 500, 600));
			var (f, m, _) = JointForceResolver.ChordAvgLoad(QuickChord(), le);
			AssertVec(new Vec3(500, 1000, 1500), f);
			AssertVec(new Vec3(200, 250, 300), m);
		}

		[Test]
		public void OneEnd_BeginOnly_IsMinusHalfOfBegin()
		{
			// Begin n=1000 (compression), my=500, the End loading absent: (0 - Begin)/2 = n -500, my -250.
			var le = Le(Load(1, ConLoadEffectPositionEnum.Begin, 1000, 0, 0, 0, 500, 0));
			var (f, m, _) = JointForceResolver.ChordAvgLoad(QuickChord(), le);
			AssertVec(new Vec3(-500, 0, 0), f);
			AssertVec(new Vec3(0, -250, 0), m);
		}

		[Test]
		public void OneEndModel_LoadEffectOneEnd_AverageIsHalfOfTheEndLoading()
		{
			// one_end.ideaCon, chord CHORD (global frame), load effect 13 "OneEnd" read from 26.1.0.5973:
			// End n = -5770829.244490935, vz = 475000; Begin all zero (the service fills the missing end).
			// Hand: F = (-5770829.244490935/2, 0, 475000/2) = (-2885414.6222454675, 0, 237500).
			var chord = new JointMemberData
			{
				Id = 1, Name = "CHORD", IsContinuous = true,
				AxisX = new Vec3(1, 0, 0), AxisY = new Vec3(0, 1, 0), AxisZ = new Vec3(0, 0, 1),
			};
			var le = Le(
				Load(2, ConLoadEffectPositionEnum.End, -950000, 0, 0, 0, 0, 0),
				Load(1, ConLoadEffectPositionEnum.End, -5770829.244490935, 0, 475000, 0, 0, 0),
				Load(1, ConLoadEffectPositionEnum.Begin, 0, 0, 0, 0, 0, 0));
			var (f, m, _) = JointForceResolver.ChordAvgLoad(chord, le);
			AssertVec(new Vec3(-2885414.6222454675, 0, 237500), f, 1e-3);
			AssertVec(Vec3.Zero, m);
		}

		[Test]
		public void SymmetricThroughChord_EndEqualsMinusBegin_AverageEqualsEnd()
		{
			// Begin = -End on every component: (End - (-End))/2 = End. Off-axis chord frame so a component
			// mixed up between the local axes would show: ax = (0,1,0), ay = (-1,0,0), az = (0,0,1).
			// End n=800, vy=-300, vz=200, mx=40, my=-50, mz=60.
			// F = 800*ax + (-300)*ay + 200*az = (300, 800, 200); M = 40*ax + (-50)*ay + 60*az = (50, 40, 60).
			var chord = new JointMemberData
			{
				Id = 1, Name = "M1", IsContinuous = true,
				AxisX = new Vec3(0, 1, 0), AxisY = new Vec3(-1, 0, 0), AxisZ = new Vec3(0, 0, 1),
			};
			var le = Le(
				Load(1, ConLoadEffectPositionEnum.End, 800, -300, 200, 40, -50, 60),
				Load(1, ConLoadEffectPositionEnum.Begin, -800, 300, -200, -40, 50, -60));
			var (f, m, _) = JointForceResolver.ChordAvgLoad(chord, le);
			AssertVec(new Vec3(300, 800, 200), f);
			AssertVec(new Vec3(50, 40, 60), m);
		}
	}
}
