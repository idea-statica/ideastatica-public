using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Tests of the C# NORSOK §6.4 engine (<see cref="Norsok64Engine"/>). Every expected value is
	/// computed by hand from the clauses (Table 6-3, Table 6-4, (6.52) to (6.57)) and written in the
	/// comment of its test; none is read back from the engine or from the python prototype. The
	/// K, X and T/Y cases take the chord stresses of the reviewer's hand verification scripts as
	/// inputs and were recomputed from the clauses with an independent calculation, which agrees
	/// with the pinned values to the printed precision.
	/// </summary>
	[TestFixture]
	public class Norsok64EngineTests
	{
		// tolerances (the hand values are written to 3–4 decimals)
		private const double QuTol = 0.01;
		private const double NRdTol = 0.5;    // kN
		private const double MRdTol = 0.5;    // kNm
		private const double UtilTol = 0.002;
		private const double QfTol = 0.001;

		private static double Kn(double n) => n / 1e3;    // N   → kN
		private static double Knm(double nm) => nm / 1e3;  // N·m → kNm

		[Test]
		public void KJoint_InCompression_MatchesHandCalculation()
		{
			// D 508 x 16, d 300 x 12, theta 45, gap 60 mm, f_y 355 MPa, gamma_M 1.15, no chord stress (Q_f = 1).
			// beta = 300 / 508 = 0.59055, gamma = 508 / 32 = 15.875, tau = 0.75, Q_beta = 1 (beta <= 0.6),
			// Q_g: g/D = 0.11811, 1 + 0.2 * (1 - 2.8 * 0.11811)^3 = 1.05996
			// Q_u,K = min(16 + 1.2 gamma, 40) * beta^1.2 * Q_g = 35.05 * 0.53151 * 1.05996 = 19.746
			// Q_u,Y(compression) = min(2.8 + (20 + 0.8 gamma) beta^1.6, 2.8 + 36 beta^1.6) = 16.879
			// Q_u,X(compression) = (2.8 + (12 + 0.1 gamma) beta) Q_beta = 10.824
			// f_y T^2 / (gamma_M sin theta) = 111.760 kN: N_Rd = 2206.85 (K), 1886.35 (Y), 1209.70 (X) kN
			// Q_u,ipb = (5 + 0.7 gamma) beta^1.2 = 8.5639, Q_u,opb = 2.5 + (4.5 + 0.2 gamma) beta^2.6 = 4.4514
			// M_Rd,ip = 111.760 * 0.3 * 8.5639 = 287.13 kNm, M_Rd,op = 111.760 * 0.3 * 4.4514 = 149.25 kNm
			// util = 800 / 2206.85 + (40 / 287.13)^2 + 10 / 149.25 = 0.36251 + 0.01941 + 0.06700 = 0.44892
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 1.0, frY: 0.0, frX: 0.0,
				nSdKn: -800, mipSdKnm: 40, mopSdKnm: 10);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.Beta, Is.EqualTo(0.591).Within(0.001), "β");
				Assert.That(r.Gamma, Is.EqualTo(15.88).Within(0.01), "γ");
				Assert.That(r.Tau, Is.EqualTo(0.750).Within(0.001), "τ");
				Assert.That(r.QBeta, Is.EqualTo(1.000).Within(0.001), "Qβ");
				Assert.That(r.Qg, Is.EqualTo(1.060).Within(0.001), "Qg");
				Assert.That(r.LoadAxial, Is.EqualTo("compression"));
				Assert.That(r.WithinRange, Is.True);

				Assert.That(Knm(r.MRdIp), Is.EqualTo(287.1).Within(MRdTol), "M_Rd,ip");
				Assert.That(Knm(r.MRdOp), Is.EqualTo(149.2).Within(MRdTol), "M_Rd,op");

				Assert.That(r.PerClass[Joint64Class.K].QuAxial, Is.EqualTo(19.746).Within(QuTol), "Qu K");
				Assert.That(r.PerClass[Joint64Class.Y].QuAxial, Is.EqualTo(16.879).Within(QuTol), "Qu Y");
				Assert.That(r.PerClass[Joint64Class.X].QuAxial, Is.EqualTo(10.824).Within(QuTol), "Qu X");
				Assert.That(Kn(r.PerClass[Joint64Class.K].NRd), Is.EqualTo(2206.9).Within(NRdTol), "N_Rd K");
				Assert.That(Kn(r.PerClass[Joint64Class.Y].NRd), Is.EqualTo(1886.3).Within(NRdTol), "N_Rd Y");
				Assert.That(Kn(r.PerClass[Joint64Class.X].NRd), Is.EqualTo(1209.7).Within(NRdTol), "N_Rd X");

				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(2206.9).Within(NRdTol), "N_Rd weighted");
				Assert.That(r.UtilWeighted, Is.EqualTo(0.449).Within(UtilTol), "util");
				Assert.That(r.Passed, Is.True);
			});
		}

		[Test]
		public void KJoint_MatchesHandCalculation()
		{
			// The reviewer's K hand verification (NORSOK CHAPTER 6.4 K AND KT-JOINTS), recomputed from the clauses.
			var inp = Joint64Input.FromKn(
				D: 457, T: 16, fyChord: 355, d: 273, t: 12, fyBrace: 355, thetaDeg: 45, g: 257,
				frK: 1.0,
				nSdKn: 250, mipSdKnm: 40, mopSdKnm: 20,
				sigmaASdMpa: 5.549, sigmaMySdMpa: 37.604, sigmaMzSdMpa: -0.762);
			var r = Norsok64Engine.CheckJoint(inp);
			var k = r.PerClass[Joint64Class.K];

			Assert.Multiple(() =>
			{
				Assert.That(r.Beta, Is.EqualTo(0.5974).Within(0.0005), "β");
				Assert.That(r.Gamma, Is.EqualTo(14.281).Within(0.01), "γ");
				Assert.That(r.Qg, Is.EqualTo(1.0).Within(0.001), "Qg");
				Assert.That(r.QBeta, Is.EqualTo(1.0).Within(0.001), "Qβ");
				Assert.That(k.QuAxial, Is.EqualTo(17.8573).Within(QuTol), "Qu axial");
				Assert.That(r.QuIpb, Is.EqualTo(8.0816).Within(QuTol), "Qu ipb");
				Assert.That(r.QuOpb, Is.EqualTo(4.4271).Within(QuTol), "Qu opb");
				Assert.That(k.QfAxialA2, Is.EqualTo(0.00717).Within(0.0001), "A²");
				Assert.That(k.QfAxial, Is.EqualTo(0.9879).Within(QfTol), "Qf axial");
				Assert.That(r.QfMoment, Is.EqualTo(1.0003).Within(QfTol), "Qf moment");
				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(1971.57).Within(NRdTol), "N_Rd");
				Assert.That(Knm(r.MRdIp), Is.EqualTo(246.64).Within(MRdTol), "M_ip,Rd");
				Assert.That(Knm(r.MRdOp), Is.EqualTo(135.11).Within(MRdTol), "M_op,Rd");
				Assert.That(k.UtilAxialTerm, Is.EqualTo(0.1268).Within(UtilTol), "axial term");
				Assert.That(k.UtilIpTerm, Is.EqualTo(0.0263).Within(UtilTol), "ip term");
				Assert.That(k.UtilOpTerm, Is.EqualTo(0.1480).Within(UtilTol), "op term");
				Assert.That(r.UtilWeighted, Is.EqualTo(0.3011).Within(UtilTol), "util");
				Assert.That(r.Passed, Is.True);
			});
		}

		[Test]
		public void XJoint_MatchesHandCalculation()
		{
			// The reviewer's X hand verification (NORSOK CHAPTER 6.4 X CONNECTION), recomputed from the clauses.
			var inp = Joint64Input.FromKn(
				D: 457, T: 16, fyChord: 355, d: 273, t: 12, fyBrace: 355, thetaDeg: 60, g: 0,
				frK: 0.0, frY: 0.0, frX: 1.0,
				nSdKn: 1355, mipSdKnm: 0, mopSdKnm: 0);
			var r = Norsok64Engine.CheckJoint(inp);
			var x = r.PerClass[Joint64Class.X];

			Assert.Multiple(() =>
			{
				Assert.That(r.Beta, Is.EqualTo(0.5974).Within(0.0005), "β");
				Assert.That(x.QuAxial, Is.EqualTo(11.3092).Within(QuTol), "Qu axial (6.4·γ^(0.6β²))");
				Assert.That(r.QuIpb, Is.EqualTo(8.0816).Within(QuTol), "Qu ipb");
				Assert.That(r.QuOpb, Is.EqualTo(4.4271).Within(QuTol), "Qu opb");
				Assert.That(x.QfAxial, Is.EqualTo(1.0).Within(QfTol), "Qf axial");
				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(1031.98).Within(NRdTol), "N_Rd");
				Assert.That(Knm(r.MRdIp), Is.EqualTo(201.33).Within(MRdTol), "M_ip,Rd");
				Assert.That(Knm(r.MRdOp), Is.EqualTo(110.29).Within(MRdTol), "M_op,Rd");
				Assert.That(r.UtilWeighted, Is.EqualTo(1.3130).Within(UtilTol), "util");
				Assert.That(r.Passed, Is.False, "intentionally overloaded → FAIL");
			});
		}

		private static IEnumerable<TestCaseData> TyCases()
		{
			// All six share geometry D=168.3,T=8,fy=355,d=114.3,t=6.3,θ=60 (the reviewer's T/Y hand verifications, recomputed from the clauses).
			// Args: name, N_kN, Mip_kNm, Mop_kNm, σa, σmy, σmz, QuAx, N_Rd, M_ip_Rd, M_op_Rd, util
			yield return new TestCaseData("PURE_TENSION", 250.0, 0.0, 0.0, -15.513, 0.0, 0.0,
				20.3743, 457.99, 20.07, 12.69, 0.5459);
			yield return new TestCaseData("PURE_COMPRESSION", -150.0, 0.0, 0.0, 9.308, 0.0, 0.0,
				18.0998, 415.93, 20.36, 12.88, 0.3606);
			yield return new TestCaseData("IN_PLANE_BENDING", 0.0, 20.0, 0.0, 0.0, -64.867, 0.0,
				20.3743, 457.13, 20.10, 12.71, 0.9904);
			yield return new TestCaseData("OUT_OF_PLANE_BENDING", 0.0, 0.0, -12.0, 0.0, 0.0, 19.460,
				20.3743, 464.11, 20.25, 12.81, 0.9371);
			yield return new TestCaseData("INTERACTION_TENSION", 100.0, 10.0, -5.0, -6.205, -32.433, 8.433,
				20.3743, 460.20, 20.15, 12.74, 0.8561);
			yield return new TestCaseData("INTERACTION_COMPRESSION", -100.0, 10.0, -5.0, 6.205, -32.433, 8.433,
				18.0998, 413.16, 20.29, 12.83, 0.8747);
		}

		[TestCaseSource(nameof(TyCases))]
		public void TYJoint_MatchesHandCalculation(string name, double nKn, double mipKnm, double mopKnm,
			double sa, double smy, double smz,
			double quAx, double nRd, double mIpRd, double mOpRd, double util)
		{
			var inp = Joint64Input.FromKn(
				D: 168.3, T: 8, fyChord: 355, d: 114.3, t: 6.3, fyBrace: 355, thetaDeg: 60, g: 0,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: nKn, mipSdKnm: mipKnm, mopSdKnm: mopKnm,
				sigmaASdMpa: sa, sigmaMySdMpa: smy, sigmaMzSdMpa: smz);
			var r = Norsok64Engine.CheckJoint(inp);
			var y = r.PerClass[Joint64Class.Y];

			Assert.Multiple(() =>
			{
				Assert.That(r.Beta, Is.EqualTo(0.6791).Within(0.0005), $"{name} β");
				Assert.That(r.Gamma, Is.EqualTo(10.5188).Within(0.01), $"{name} γ");
				Assert.That(r.QuIpb, Is.EqualTo(7.7711).Within(QuTol), $"{name} Qu ipb");
				Assert.That(r.QuOpb, Is.EqualTo(4.9149).Within(QuTol), $"{name} Qu opb");
				Assert.That(y.QuAxial, Is.EqualTo(quAx).Within(QuTol), $"{name} Qu axial");
				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(nRd).Within(NRdTol), $"{name} N_Rd");
				Assert.That(Knm(r.MRdIp), Is.EqualTo(mIpRd).Within(MRdTol), $"{name} M_ip,Rd");
				Assert.That(Knm(r.MRdOp), Is.EqualTo(mOpRd).Within(MRdTol), $"{name} M_op,Rd");
				Assert.That(r.UtilWeighted, Is.EqualTo(util).Within(UtilTol), $"{name} util");
				Assert.That(r.Passed, Is.True, $"{name} verdict");
			});
		}

		/// <summary>
		/// The overview's range qualifier is BUILT from the engine's own validity dictionary, so the
		/// row and the derivation table can never disagree about which condition failed.
		///
		/// Guards the production half of the round-2 §4.1 fix. The consuming half (CheckWorkflow.Roll)
		/// has its own tests; without this one, `RangeQualifierOf` could return null for every joint
		/// and the roll-up tests would still pass on their fixtures.
		/// </summary>
		[Test]
		public void RangeQualifier_NamesTheParameterAndItsValue()
		{
			// θ = 20° — CON11/M1 in the reviewed report: inside every other range, outside 30–90°.
			var outOfRange = Joint64Input.FromKn(
				D: 141, T: 6.5, fyChord: 355, d: 76, t: 3.5, fyBrace: 355, thetaDeg: 20, g: 50,
				frK: 0.0, frY: 0.0, frX: 1.0,
				nSdKn: 33.7, mipSdKnm: 0.32, mopSdKnm: 1.23);
			var rOut = Norsok64Engine.CheckJoint(outOfRange);

			// the same joint at 45° — inside every range
			var inRange = Joint64Input.FromKn(
				D: 141, T: 6.5, fyChord: 355, d: 76, t: 3.5, fyBrace: 355, thetaDeg: 45, g: 50,
				frK: 0.0, frY: 0.0, frX: 1.0,
				nSdKn: 33.7, mipSdKnm: 0.32, mopSdKnm: 1.23);
			var rIn = Norsok64Engine.CheckJoint(inRange);

			string? qOut = Joint64ReportAdapter.RangeQualifierOf("M1", rOut);
			string? qIn = Joint64ReportAdapter.RangeQualifierOf("M1", rIn);

			Assert.Multiple(() =>
			{
				Assert.That(rOut.WithinRange, Is.False, "control: 20° really is out of range");
				Assert.That(rIn.WithinRange, Is.True, "control: 45° really is inside");

				Assert.That(qIn, Is.Null, "a joint inside every range carries no qualifier");

				Assert.That(qOut, Is.Not.Null);
				Assert.That(qOut, Does.StartWith("M1:"), "the brace it belongs to");
				Assert.That(qOut, Does.Contain("20.0"), "the value that breached");
				Assert.That(qOut, Does.Contain("30–90"), "the range it breached");
				// θ is the ONLY breach here, so no other parameter may be named — a qualifier that
				// listed every condition would be as unhelpful as one that named none.
				Assert.That(qOut, Does.Not.Contain("β"), "β is inside; do not name it");
				Assert.That(qOut, Does.Not.Contain("γ"), "γ is inside; do not name it");
			});
		}

		/// <summary>
		/// Decimal points, not the machine's comma. The qualifier goes into the overview row of an
		/// exported report, and this project has re-introduced a locale bug five separate times.
		/// </summary>
		[Test]
		public void RangeQualifier_UsesDecimalPoints()
		{
			var inp = Joint64Input.FromKn(
				D: 141, T: 6.5, fyChord: 355, d: 76, t: 3.5, fyBrace: 355, thetaDeg: 20, g: 50,
				frK: 0.0, frY: 0.0, frX: 1.0,
				nSdKn: 33.7, mipSdKnm: 0.32, mopSdKnm: 1.23);

			var prev = System.Threading.Thread.CurrentThread.CurrentCulture;
			try
			{
				System.Threading.Thread.CurrentThread.CurrentCulture =
					new System.Globalization.CultureInfo("cs-CZ");
				string? q = Joint64ReportAdapter.RangeQualifierOf("M1", Norsok64Engine.CheckJoint(inp));

				Assert.That(q, Does.Contain("20.0"), "point, even under a comma-decimal culture");
				Assert.That(q, Does.Not.Contain("20,0"));
			}
			finally
			{
				System.Threading.Thread.CurrentThread.CurrentCulture = prev;
			}
		}

		[Test]
		public void OutOfRange_AppliesLesserCapacity_641()
		{
			// γ = 60 (> 50) — §6.4.3.1: usable strength = LESSER of actual-vs-clamped capacity.
			// D 1200 x 10, d 300 x 10, theta 45, gap 100 mm, f_y 355 MPa, no chord stress. beta = 0.25, gamma = 60.
			// Q_g: g/D = 0.08333, 1 + 0.2 * (1 - 2.8 * 0.08333)^3 = 1.09013
			// Q_u,K = min(16 + 1.2 * 60, 40) * beta^1.2 * Q_g = 40 * 0.18946 * 1.09013 = 8.2616 (does not depend on gamma)
			// f_y T^2 / (gamma_M sin theta) = 43.656 kN: N_Rd = 360.67 kN in both passes
			// gamma 60: Q_u,ipb = 8.9048, Q_u,opb = 2.9489: M_Rd,ip = 116.63, M_Rd,op = 38.621 kNm
			// gamma 50: Q_u,ipb = 7.5786, Q_u,opb = 2.8945: M_Rd,ip =  99.26, M_Rd,op = 37.908 kNm (the lesser)
			// util = 500 / 360.67 + (30 / 99.2555)^2 + 10 / 37.908 = 1.38631 + 0.09136 + 0.26379 = 1.74146
			var inp = Joint64Input.FromKn(
				D: 1200, T: 10, fyChord: 355, d: 300, t: 10, fyBrace: 355, thetaDeg: 45, g: 100,
				frK: 1.0, nSdKn: -500, mipSdKnm: 30, mopSdKnm: 10);

			var actual = Norsok64Engine.CheckJointOnce(inp);
			var check = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				// geometry fields ALWAYS reflect actual, never the clamped pass
				Assert.That(check.Beta, Is.EqualTo(0.25).Within(0.001), "β actual");
				Assert.That(check.Gamma, Is.EqualTo(60.0).Within(0.01), "γ actual");
				Assert.That(check.WithinRange, Is.False, "out of range");
				// lesser capacity: clamped M_Rd ≤ actual M_Rd
				Assert.That(check.MRdIp, Is.LessThanOrEqualTo(actual.MRdIp + 1e-6), "M_ip,Rd lesser");
				Assert.That(check.MRdOp, Is.LessThanOrEqualTo(actual.MRdOp + 1e-6), "M_op,Rd lesser");
				// pinned numbers
				Assert.That(Kn(check.NRdWeighted), Is.EqualTo(360.67).Within(NRdTol), "N_Rd");
				Assert.That(Knm(check.MRdIp), Is.EqualTo(99.26).Within(MRdTol), "M_ip,Rd");
				Assert.That(Knm(check.MRdOp), Is.EqualTo(37.91).Within(MRdTol), "M_op,Rd");
				Assert.That(check.UtilWeighted, Is.EqualTo(1.7415).Within(UtilTol), "util");
				Assert.That(check.Passed, Is.False);
			});
		}

		[Test]
		public void ChordOverstress_ForcesFail_WithInfiniteUtil()
		{
			// Heavy chord stress drives Qf (no floor in the norm) → the active class's N_Rd < 0.
			// The weighted resistance is then meaningless: Util = +infinity, not a small finite number.
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
				sigmaASdMpa: -320, sigmaMySdMpa: 330, sigmaMzSdMpa: 250);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.PerClass[Joint64Class.Y].NRd, Is.LessThan(0.0), "Y N_Rd negative");
				Assert.That(Kn(r.PerClass[Joint64Class.Y].NRd), Is.EqualTo(-1116.87).Within(NRdTol));
				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(double.IsPositiveInfinity(r.UtilWeighted), Is.True, "util is +infinity");
				Assert.That(r.Passed, Is.False);
			});
		}

		/// <summary>
		/// Same joint at theta 20 deg: the limiting pass runs (§6.4.3.1) and must give +infinity too.
		/// Before, only a non-positive M_Rd did, so a negative axial resistance became an axial term of 0.
		/// </summary>
		[Test]
		public void ChordOverstress_LimitingPath_GivesInfiniteUtilToo()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 20, g: 60,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
				sigmaASdMpa: -320, sigmaMySdMpa: 330, sigmaMzSdMpa: 250);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.True, "control: theta 20 deg runs the limiting pass");
				Assert.That(r.MRdIp, Is.GreaterThan(0.0), "control: the moment resistances are positive");
				Assert.That(r.MRdOp, Is.GreaterThan(0.0));
				Assert.That(r.NRdWeighted, Is.LessThan(0.0), "the active Y resistance is negative");
				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(double.IsPositiveInfinity(r.UtilWeighted), Is.True);
				Assert.That(r.Passed, Is.False);
			});
		}

		/// <summary>
		/// An active moment term with a non-positive resistance: a pure-moment brace (no axial share)
		/// on a chord stressed so far that Q_f(moment) &lt; 0. (M_ip/M_Rd,ip)^2 is positive for a negative
		/// M_Rd and |M_op|/M_Rd,op is negative, so the sum used to look finite and small.
		/// </summary>
		[TestCase(10.0, 0.0, TestName = "in-plane moment active")]
		[TestCase(0.0, 5.0, TestName = "out-of-plane moment active")]
		public void ChordOverstress_ActiveMomentTerm_GivesInfiniteUtil(double mipKnm, double mopKnm)
		{
			// Hand value: sa -340, smy 400, smz 300, fy 355 MPa: A^2 = 0.91729 + 250000/204160.5 = 2.1415,
			// Q_f(moment) = 1 + 0.2 * (-0.95775) - 0.4 * 2.1415 = -0.0483.
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 0.0, frY: 0.0, frX: 0.0,
				nSdKn: 0, mipSdKnm: mipKnm, mopSdKnm: mopKnm,
				sigmaASdMpa: -340, sigmaMySdMpa: 400, sigmaMzSdMpa: 300);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.QfMoment, Is.EqualTo(-0.0483).Within(QfTol), "Q_f (moment), by hand");
				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(double.IsPositiveInfinity(r.UtilWeighted), Is.True);
				Assert.That(r.Passed, Is.False);
			});
		}

		/// <summary>
		/// Only an ACTIVE term triggers +infinity. Here the chord state makes the Y resistance negative
		/// (Q_f(Y) = -0.592) but the brace is pure K (Q_f(K) = +0.209, Q_f(moment) = +0.159): its
		/// utilisation is finite and the joint is not chord overstressed.
		/// </summary>
		[Test]
		public void InactiveClassWithNegativeResistance_DoesNotTriggerInfinity()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 1.0, frY: 0.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
				sigmaASdMpa: -320, sigmaMySdMpa: 330, sigmaMzSdMpa: 250);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.PerClass[Joint64Class.Y].NRd, Is.LessThan(0.0), "control: Y really is negative");
				Assert.That(r.ChordOverstressed, Is.False);
				Assert.That(double.IsFinite(r.UtilWeighted), Is.True);
				Assert.That(r.UtilWeighted, Is.GreaterThan(0.0));
			});
		}

		/// <summary>
		/// A pure-moment brace (all axial shares 0) on a healthy chord stays finite: the absent axial
		/// term is 0, not a resistance of 0.
		/// </summary>
		[Test]
		public void PureMomentBrace_OnAHealthyChord_StaysFinite()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 0.0, frY: 0.0, frX: 0.0,
				nSdKn: 0, mipSdKnm: 10, mopSdKnm: 5);
			var r = Norsok64Engine.CheckJoint(inp);

			// Hand value: the geometry of the K self-test above, beta 0.59055, gamma 15.875, M_Rd,ip = 287.13 kNm and
			// M_Rd,op = 149.25 kNm (Q_f = 1, no chord stress); util = (10 / 287.13)^2 + 5 / 149.25 = 0.0012130 + 0.0335016.
			Assert.Multiple(() =>
			{
				Assert.That(r.ChordOverstressed, Is.False);
				Assert.That(Knm(r.MRdIp), Is.EqualTo(287.130).Within(0.001));
				Assert.That(Knm(r.MRdOp), Is.EqualTo(149.246).Within(0.001));
				Assert.That(r.UtilWeighted, Is.EqualTo(0.0347146).Within(1e-6));
				Assert.That(r.UtilWeighted, Is.LessThan(1.0));
				Assert.That(r.Passed, Is.True);
			});
		}

		/// <summary>The reason text names the cause and carries the Q_f value (hand value -0.592 for Y here).</summary>
		[Test]
		public void ChordOverstressedReason_NamesQfAndItsValue()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
				sigmaASdMpa: -320, sigmaMySdMpa: 330, sigmaMzSdMpa: 250);
			var r = Norsok64Engine.CheckJoint(inp);

			var prev = System.Threading.Thread.CurrentThread.CurrentCulture;
			try
			{
				System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("cs-CZ");
				Assert.Multiple(() =>
				{
					Assert.That(Norsok64Engine.ChordOverstressedReason(inp, r),
						Is.EqualTo("chord overstressed (Q_f <= 0): Q_f = -0.59"));
					Assert.That(Norsok64Engine.ChordOverstressedReason(inp, MultiModeResult()), Is.Null,
						"a healthy joint has no reason");
				});
			}
			finally
			{
				System.Threading.Thread.CurrentThread.CurrentCulture = prev;
			}
		}

		// ── §6.4.3.1 validity range: g/D >= -0.6 for K joints ─────────────────────
		//
		// The clause writes it NON-strict (N-004 Rev. 3 p. 28, read off the clause page). The engine
		// tested `gD > -0.6`, so a K joint at exactly the limit was declared outside the validity
		// range and its resistance was taken as the lesser of two passes with the extrapolation
		// caveat printed — on geometry the standard admits. The other three conditions were already
		// non-strict, which is what made this one look deliberate.
		//
		// Nothing tested this condition at all, in either form, so the rename of its dictionary key
		// (from "g/D>-0.6 (K)") could have broken the report's mapping unnoticed. That is the second
		// reason this test exists.

		/// <summary>
		/// A K joint exactly at g/D = -0.6 is INSIDE the range, and the report can name the
		/// condition — the adapter's message must resolve, not fall through to the raw key.
		/// </summary>
		[TestCase(-0.6, true, TestName = "g/D = -0.6 exactly is admitted (non-strict)")]
		[TestCase(-0.5999, true, TestName = "just inside")]
		[TestCase(-0.6001, false, TestName = "just outside")]
		public void TheGapRatioLimitIsNonStrict(double gd, bool expectedWithin)
		{
			const double d = 0.141, bigT = 0.0065;
			var inp = Joint64Input.FromSI(
				D: d, T: bigT, fyChord: 355e6,
				d: 0.076, t: 0.0035, fyBrace: 355e6,
				thetaDeg: 60.0, g: gd * d,           // the gap that produces this g/D
				frK: 1.0, frY: 0.0, frX: 0.0,
				nSd: -10e3, mipSd: 0.0, mopSd: 0.0,
				sigmaASd: 0.0, sigmaMySd: 0.0, sigmaMzSd: 0.0,
				gammaM: 1.15);

			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.GD, Is.EqualTo(gd).Within(1e-9), "the fixture really produces this g/D");
				Assert.That(r.Validity.ContainsKey("g/D>=-0.6 (K)"), Is.True,
					"the condition is keyed non-strictly; the report's adapter matches this string "
					+ "and would print the raw key if it changed");
				Assert.That(r.Validity["g/D>=-0.6 (K)"], Is.EqualTo(expectedWithin));
				Assert.That(r.LimitingPassApplied, Is.EqualTo(!expectedWithin),
					"the limiting pass runs exactly when the validity flag says out of range");
			});
		}

		// ── §6.4.3.1 range tolerance (decision F7) ─────────────────────────────────
		//
		// A value ON a limit is in range and does not trigger the limiting pass; floating-point noise
		// (a nominal 30 deg brace reads 29.999999999999993 deg from acos) must not change that.

		private static JointResult64 CheckAtLimit(double D, double T, double d, double thetaDeg, double g,
			double frK = 1.0, double frY = 0.0)
			=> Norsok64Engine.CheckJoint(Joint64Input.FromSI(
				D: D, T: T, fyChord: 355e6, d: d, t: 0.004, fyBrace: 355e6,
				thetaDeg: thetaDeg, g: g, frK: frK, frY: frY, frX: 0.0,
				nSd: -10e3, mipSd: 0.0, mopSd: 0.0, gammaM: 1.15));

		/// <summary>
		/// Every limit, exactly and with rounding noise one ulp-scale step to the wrong side, is in range
		/// with no limiting pass; the same joint with a clearly outside value is out of range with one.
		/// </summary>
		[TestCase(0.141, 0.0065, 0.0282, 60.0, 0.05, TestName = "beta 0.2 exactly")]
		[TestCase(0.141, 0.0065, 0.0282 * (1 - 1e-12), 60.0, 0.05, TestName = "beta 0.2 minus 1e-12 relative")]
		[TestCase(0.141, 0.141 / 100, 0.076, 60.0, 0.05, TestName = "gamma 50 exactly")]
		[TestCase(0.141, 0.141 / 100 * (1 - 1e-12), 0.076, 60.0, 0.05, TestName = "gamma 50 plus 1e-12 relative")]
		[TestCase(0.141, 0.0065, 0.076, 30.0, 0.05, TestName = "theta 30 exactly")]
		[TestCase(0.141, 0.0065, 0.076, 29.999999999999993, 0.05, TestName = "theta 29.999999999999993 (acos of a 30 deg brace)")]
		[TestCase(0.141, 0.0065, 0.076, 90.0 + 1e-9, 0.05, TestName = "theta 90 plus 1e-9")]
		[TestCase(0.141, 0.0065, 0.076, 60.0, -0.6 * 0.141, TestName = "g/D -0.6 exactly")]
		[TestCase(0.141, 0.0065, 0.076, 60.0, -0.6 * 0.141 * (1 + 1e-12), TestName = "g/D -0.6 minus 1e-12 relative")]
		public void ALimitValueIsInRange_AndDoesNotTriggerTheLimitingPass(
			double D, double T, double d, double thetaDeg, double g)
		{
			var r = CheckAtLimit(D, T, d, thetaDeg, g);

			Assert.Multiple(() =>
			{
				Assert.That(r.Validity.Values, Has.All.True, "every validity flag");
				Assert.That(r.WithinRange, Is.True);
				Assert.That(r.LimitingPassApplied, Is.False, "no limiting pass on a value on the limit");
			});
		}

		[TestCase(0.141, 0.0065, 0.0282 * 0.99, 60.0, 0.05, TestName = "beta 0.198")]
		[TestCase(0.141, 0.0065, 0.141 * 1.01, 60.0, 0.05, TestName = "beta 1.01")]
		[TestCase(0.141, 0.141 / 100 * 0.99, 0.076, 60.0, 0.05, TestName = "gamma 50.5")]
		[TestCase(0.141, 0.141 / 20 * 1.01, 0.076, 60.0, 0.05, TestName = "gamma 9.9")]
		[TestCase(0.141, 0.0065, 0.076, 29.9, 0.05, TestName = "theta 29.9")]
		[TestCase(0.141, 0.0065, 0.076, 90.1, 0.05, TestName = "theta 90.1")]
		[TestCase(0.141, 0.0065, 0.076, 60.0, -0.61 * 0.141, TestName = "g/D -0.61")]
		public void AClearlyOutsideValueTriggersTheLimitingPass(
			double D, double T, double d, double thetaDeg, double g)
		{
			var r = CheckAtLimit(D, T, d, thetaDeg, g);

			Assert.Multiple(() =>
			{
				Assert.That(r.WithinRange, Is.False);
				Assert.That(r.LimitingPassApplied, Is.True);
			});
		}

		/// <summary>
		/// The 30 deg brace of the decision: with theta from acos the status was QUALIFIED because the
		/// limiting pass ran; the capacity is the same as for exactly 30 deg.
		/// </summary>
		[Test]
		public void ThetaFromAcosOfA30DegBrace_GivesTheCapacityOfExactly30Deg()
		{
			double thetaAcos = Math.Acos(Math.Cos(30.0 * Math.PI / 180.0)) * 180.0 / Math.PI;
			var noisy = CheckAtLimit(0.141, 0.0065, 0.076, thetaAcos, 0.05);
			var exact = CheckAtLimit(0.141, 0.0065, 0.076, 30.0, 0.05);

			Assert.Multiple(() =>
			{
				Assert.That(thetaAcos, Is.Not.EqualTo(30.0), "control: the noise is really there");
				Assert.That(noisy.WithinRange, Is.True);
				Assert.That(noisy.LimitingPassApplied, Is.False);
				Assert.That(noisy.NRdWeighted, Is.EqualTo(exact.NRdWeighted).Within(1e-6));
			});
		}

		/// <summary>g/D only matters for K: a Y brace with a gap below the limit is not out of range.</summary>
		[Test]
		public void AGapBelowTheLimit_IsIgnoredForANonKBrace()
		{
			var r = CheckAtLimit(0.141, 0.0065, 0.076, 60.0, -0.7 * 0.141, frK: 0.0, frY: 1.0);

			Assert.Multiple(() =>
			{
				Assert.That(r.WithinRange, Is.True);
				Assert.That(r.LimitingPassApplied, Is.False);
			});
		}

		// ── Q_g in the interpolation band, note (b) under Table 6-3 ────────────────
		//
		// Round 3 of the report review reported this as the highest-priority finding: a printed
		// Q_g = 1.188 at g/D = 0.011 "cannot be an interpolated value", because interpolation is
		// bounded above by the first expression at g/D = 0.05, which is 1.127. The estimated
		// consequence was N_Rd 241.9 -> 171 kN and a utilisation 47.6 % -> 67 %, non-conservative.
		//
		// It is not a defect: the bound is inverted. It holds only when Qg_neg < Qg_pos, and on this
		// geometry Qg_neg = 1.283 > Qg_pos = 1.127, so across the band interpolation DECREASES with
		// g/D and every value in it sits ABOVE 1.127. 1.188 is the correct interpolated value.
		//
		// The reviewer could not have known — the report prints Q_g as a label and a number with no
		// substitution and no statement of the branch, unlike every other quantity beside it. These
		// tests exist because that exchange cost a round: the band was covered only through whole
		// joints, and not one fixture landed inside it.

		/// <summary>
		/// The exact case from the review, computed by the engine rather than by hand.
		///
		/// CON1/M1: D = 141, T = 6.5, t = 3.5, both materials 355 MPa, g/D = 0.011.
		/// </summary>
		[Test]
		public void QgInterpolatesInsideTheBandAndMayExceedTheUpperExpression()
		{
			const double d = 0.141, t = 0.0035, bigT = 0.0065, fy = 355e6;
			double gamma = d / (2 * bigT);

			double qgBand = Norsok64Engine.Qg(0.011 * d, d, t, bigT, fy, fy, gamma);
			double qgAtPlus = Norsok64Engine.Qg(0.05 * d, d, t, bigT, fy, fy, gamma);
			double qgAtMinus = Norsok64Engine.Qg(-0.05 * d, d, t, bigT, fy, fy, gamma);

			Assert.Multiple(() =>
			{
				Assert.That(qgBand, Is.EqualTo(1.1878).Within(0.0005),
					"the value the report prints as 1.188");
				Assert.That(qgAtPlus, Is.EqualTo(1.1272).Within(0.0005),
					"the g/D >= 0.05 expression at the band edge");
				Assert.That(qgAtMinus, Is.EqualTo(1.2827).Within(0.0005),
					"and the g/D <= -0.05 expression, which is the LARGER of the two here");
				Assert.That(qgBand, Is.GreaterThan(qgAtPlus),
					"so a value in the band legitimately exceeds the upper-branch edge value — the "
					+ "assumption that it cannot is what produced the round-3 finding");
			});
		}

		/// <summary>
		/// Continuous at both edges and monotonic across the band — the property that makes the
		/// interpolation an interpolation, and the one a reader cannot check from the report today.
		/// </summary>
		[Test]
		public void QgIsContinuousAtBothBandEdgesAndMonotonicBetweenThem()
		{
			const double d = 0.141, t = 0.0035, bigT = 0.0065, fy = 355e6;
			double gamma = d / (2 * bigT);
			double Q(double gD) => Norsok64Engine.Qg(gD * d, d, t, bigT, fy, fy, gamma);

			Assert.Multiple(() =>
			{
				// no step where the branches meet: just inside vs just outside
				Assert.That(Q(0.0499), Is.EqualTo(Q(0.0501)).Within(0.002), "continuous at +0.05");
				Assert.That(Q(-0.0501), Is.EqualTo(Q(-0.0499)).Within(0.002), "continuous at -0.05");

				double[] gd = { -0.05, -0.03, -0.01, 0.0, 0.011, 0.03, 0.05 };
				for (int i = 1; i < gd.Length; i++)
					Assert.That(Q(gd[i]), Is.LessThan(Q(gd[i - 1])),
						$"Qg must fall from g/D {gd[i - 1]} to {gd[i]} on this geometry");
			});
		}

		/// <summary>
		/// The other direction, so the test above is not passing on a coincidence of one geometry:
		/// where the NEGATIVE branch is the smaller of the two, the band rises with g/D instead and
		/// a band value is below the upper edge. Both orderings are legitimate; that is the point.
		/// </summary>
		[Test]
		public void WhichWayTheBandRunsDependsOnTheGeometry()
		{
			// A thin brace on a stocky chord makes phi small, so Qg_neg drops below Qg_pos.
			const double d = 0.5, t = 0.004, bigT = 0.04, fy = 355e6;
			double gamma = d / (2 * bigT);

			double qgAtMinus = Norsok64Engine.Qg(-0.05 * d, d, t, bigT, fy, fy, gamma);
			double qgAtPlus = Norsok64Engine.Qg(0.05 * d, d, t, bigT, fy, fy, gamma);
			double qgBand = Norsok64Engine.Qg(0.0, d, t, bigT, fy, fy, gamma);

			Assert.Multiple(() =>
			{
				Assert.That(qgAtMinus, Is.LessThan(qgAtPlus),
					"this geometry is the opposite ordering to the case above");
				Assert.That(qgBand, Is.GreaterThan(qgAtMinus).And.LessThan(qgAtPlus),
					"and the band value lies between the two edges, as interpolation requires");
			});
		}

		/// <summary>
		/// A brace classified across all three modes, run through the real engine.
		///
		/// Multi-mode on purpose: on a single-mode brace the dominant-mode and weighted N_Rd are
		/// the same number, so the mixture rule of §6.4.3.2 is never exercised.
		/// </summary>
		private static JointResult64 MultiModeResult() => Norsok64Engine.CheckJoint(
			Joint64Input.FromSI(
				D: 0.141, T: 0.0065, fyChord: 355e6,
				d: 0.102, t: 0.0065, fyBrace: 355e6,
				thetaDeg: 45.0, g: 0.047,
				frK: 0.19, frY: 0.38, frX: 0.43,
				nSd: -88.8e3, mipSd: -1.2e3, mopSd: 2.4e3,
				sigmaASd: 9.27e6, sigmaMySd: -25.48e6, sigmaMzSd: 0.0,
				gammaM: 1.15));

		/// <summary>
		/// The fixture really is multi-mode and the two resistances really do differ — asserted
		/// first, because if they coincided the pinned values below would measure nothing.
		/// </summary>
		[Test]
		public void TheMultiModeFixturesTwoResistancesDiffer()
		{
			var r = MultiModeResult();

			Assert.That(r.NRdWeighted, Is.Not.EqualTo(r.PerClass[Joint64Class.X].NRd).Within(1.0),
				"the weighted and dominant-mode resistances must differ, or this fixture "
				+ "cannot exercise the mixture rule");
		}

		/// <summary>
		/// THE VALUES DO NOT MOVE. Every quantity of the multi-mode fixture, pinned.
		///
		/// The expected values were derived from the CLAUSES in a separate script, not read back
		/// out of the engine — reading them back would pin whatever the engine does, including a
		/// defect. A changed number here is not a new opinion about the number: it means something
		/// was broken.
		/// </summary>
		[Test]
		public void TheFixturesValuesArePinned()
		{
			var r = MultiModeResult();

			Assert.Multiple(() =>
			{
				Assert.That(r.Beta, Is.EqualTo(0.723404).Within(1e-6), "β = d/D");
				Assert.That(r.Gamma, Is.EqualTo(10.846154).Within(1e-6), "γ = D/2T");
				Assert.That(r.QBeta, Is.EqualTo(1.043537).Within(1e-6), "Q_β, β > 0.6 branch");
				Assert.That(r.Qg, Is.EqualTo(1.000059).Within(1e-6), "Q_g, gap branch");
				Assert.That(r.QuIpb, Is.EqualTo(8.538127).Within(1e-6), "Q_u,ipb");
				Assert.That(r.QuOpb, Is.EqualTo(5.373866).Within(1e-6), "Q_u,opb");
				Assert.That(r.QfMomentA2, Is.EqualTo(0.003862).Within(1e-6), "A²");
				Assert.That(r.QfMoment, Is.EqualTo(1.003678).Within(1e-6), "Q_f, moment");

				Assert.That(r.MRdIp / 1e3, Is.EqualTo(16.1224).Within(1e-3), "M_y,Rd [kN·m]");
				Assert.That(r.MRdOp / 1e3, Is.EqualTo(10.1474).Within(1e-3), "M_z,Rd [kN·m]");

				Assert.That(r.PerClass[Joint64Class.K].NRd / 1e3,
					Is.EqualTo(367.5876).Within(1e-3), "N_Rd, K");
				Assert.That(r.PerClass[Joint64Class.Y].NRd / 1e3,
					Is.EqualTo(368.4604).Within(1e-3), "N_Rd, Y");
				Assert.That(r.PerClass[Joint64Class.X].NRd / 1e3,
					Is.EqualTo(236.8597).Within(1e-3), "N_Rd, X");

				Assert.That(r.NRdWeighted / 1e3, Is.EqualTo(311.7063).Within(1e-3),
					"N_Rd weighted — the arithmetic mixture of §6.4.3.2");
				Assert.That(r.UtilWeighted * 100.0, Is.EqualTo(52.6938).Within(1e-3),
					"utilisation, eq (6.57)");
			});
		}

		// ── Chord overstress on a term that carries no load (decision F3, "keep the app-level rule") ──
		//
		// K brace in tension, N = 100 kN, no bending moment, on D 508 x 16, d 300 x 12, theta 45, gap 60 mm,
		// f_y 355 MPa, with a chord stress sigma_my = -780 MPa (sigma_a = sigma_mz = 0), beta 0.59055, gamma 15.875.
		// Hand values (6.55, 6.54, Table 6-4):
		//   A^2 = 780^2 / (1.62 * 355^2) = 2.98001
		//   Q_f(moment: C1 0.2, C2 0, C3 0.4)     = 1 - 0.4 * 2.98001                          = -0.19200
		//   Q_f(K axial: C1 0.2, C2 0.2, C3 0.3)  = 1 + 0.2 * 780 / (1.62 * 355) - 0.3 * 2.98001 = +0.37725
		// so M_Rd,ip and M_Rd,op are negative while the K axial resistance is positive. Their moments are 0,
		// so no active term is hit: the row is still FAIL (chord overstressed) with a finite utilisation.
		//   Q_u,K = 35.05 * beta^1.2 * Q_g = 35.05 * 0.53151 * 1.05996 = 19.7464 (Q_g: g/D 0.1181, 0.66929^3 = 0.29981)
		//   N_Rd,K = f_y T^2 / (gamma_M sin theta) * Q_u,K * Q_f(K) = 832.54 kN at 45 deg
		//   at 25 deg the limiting pass takes theta = 30 deg and the lesser capacity is 832.54 * sin 45 / sin 30 = 1177.40 kN
		[TestCase(45.0, 832.54, 0.12011, TestName = "in range")]
		[TestCase(25.0, 1177.40, 0.08493, TestName = "limiting pass")]
		public void ANonPositiveBendingResistance_OnAnInactiveTerm_StillMakesTheChordOverstressed(
			double thetaDeg, double nRdKn, double util)
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: thetaDeg, g: 60,
				frK: 1.0, frY: 0.0, frX: 0.0,
				nSdKn: 100, mipSdKnm: 0, mopSdKnm: 0,
				sigmaASdMpa: 0, sigmaMySdMpa: -780, sigmaMzSdMpa: 0);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.EqualTo(thetaDeg < 30.0), "rig: the pass that was meant to run");
				Assert.That(r.QfMoment, Is.EqualTo(-0.19200).Within(1e-4), "Q_f (moment), by hand");
				Assert.That(r.PerClass[Joint64Class.K].QfAxial, Is.EqualTo(0.37725).Within(1e-4), "Q_f (K axial), by hand");
				Assert.That(r.MRdIp, Is.LessThan(0.0), "rig: the bending resistances are not positive");
				Assert.That(r.MRdOp, Is.LessThan(0.0));
				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(nRdKn).Within(0.01), "N_Rd");

				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(r.Passed, Is.False);
				Assert.That(double.IsFinite(r.UtilWeighted), Is.True, "no active term is hit, so the utilisation is finite");
				Assert.That(r.UtilWeighted, Is.EqualTo(util).Within(1e-5), "100 kN / N_Rd");
				Assert.That(Norsok64Engine.ChordOverstressedReason(inp, r),
					Is.EqualTo("chord overstressed (Q_f <= 0): Q_f = -0.19"));
			});
		}

		// ── Decision F3 in the limiting pass, on terms other than the Y axial one ──
		//
		// theta 20 deg runs the limiting pass. Chord stress sigma_my = +800 MPa (others 0): A^2 = 800^2 / (1.62 * 355^2) = 3.13479,
		//   Q_f(K axial) = 1 - 0.2 * 800 / (1.62 * 355) - 0.3 * 3.13479 = -0.21864
		//   Q_f(moment)  = 1 - 0.4 * 3.13479                             = -0.25392
		[Test]
		public void ChordOverstress_LimitingPath_ActiveKAxialTermGivesInfiniteUtil()
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 20, g: 60,
				frK: 1.0, frY: 0.0, frX: 0.0,
				nSdKn: -200, mipSdKnm: 0, mopSdKnm: 0,
				sigmaASdMpa: 0, sigmaMySdMpa: 800, sigmaMzSdMpa: 0);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.True, "rig: the limiting pass ran");
				Assert.That(r.PerClass[Joint64Class.K].QfAxial, Is.EqualTo(-0.21864).Within(1e-4), "Q_f (K axial), by hand");
				Assert.That(r.NRdWeighted, Is.LessThan(0.0), "the active K resistance is negative");
				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(double.IsPositiveInfinity(r.UtilWeighted), Is.True);
				Assert.That(r.Passed, Is.False);
			});
		}

		// Chord stresses sigma_a -340, sigma_my 400, sigma_mz 300 MPa: A^2 = 2.14181, Q_f(moment) = 1 + 0.2 * (-0.95775) - 0.4 * 2.14181 = -0.04827.
		[TestCase(10.0, 0.0, TestName = "in-plane moment")]
		[TestCase(0.0, 5.0, TestName = "out-of-plane moment")]
		public void ChordOverstress_LimitingPath_ActiveMomentTermGivesInfiniteUtil(double mipKnm, double mopKnm)
		{
			var inp = Joint64Input.FromKn(
				D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 20, g: 60,
				frK: 0.0, frY: 0.0, frX: 0.0,
				nSdKn: 0, mipSdKnm: mipKnm, mopSdKnm: mopKnm,
				sigmaASdMpa: -340, sigmaMySdMpa: 400, sigmaMzSdMpa: 300);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.True, "rig: the limiting pass ran");
				Assert.That(r.QfMoment, Is.EqualTo(-0.04827).Within(1e-4), "Q_f (moment), by hand");
				Assert.That(r.ChordOverstressed, Is.True);
				Assert.That(double.IsPositiveInfinity(r.UtilWeighted), Is.True);
				Assert.That(r.Passed, Is.False);
			});
		}

		// ── Decision d: the limiting pass keeps the actual d, D, T and t, and sin theta uses the limited theta ──

		/// <summary>
		/// Y brace in tension on D 500 x 20, d 200 x 10 (beta 0.4, gamma 12.5), theta 25 deg, no chord stress,
		/// f_y 355 MPa. Only theta is out of range, so the limiting pass differs from the actual one in sin theta alone:
		/// sin 30 = 0.5 against sin 25 = 0.42262, i.e. every resistance is sin 25 / sin 30 = 0.84524 times the actual one.
		///   Q_u,Y(tension) = 30 beta = 12;  Q_u,ipb = (5 + 0.7 * 12.5) * 0.4^1.2 = 4.57904;  Q_u,opb = 2.5 + (4.5 + 0.2 * 12.5) * 0.4^2.6 = 3.14633
		///   N_Rd  = f_y T^2 / (gamma_M sin theta) * Q_u            = 3506.09 kN (25 deg), 2963.48 kN (30 deg)
		///   M_Rd,ip = f_y T^2 d / (gamma_M sin theta) * Q_u,ipb   = 267.576 kNm,        226.165 kNm
		///   M_Rd,op = f_y T^2 d / (gamma_M sin theta) * Q_u,opb   = 183.855 kNm,        155.401 kNm
		/// </summary>
		[Test]
		public void LimitingPass_BelowThirtyDegrees_UsesTheLimitedSinTheta_AndTheActualDimensions()
		{
			var inp = Joint64Input.FromKn(
				D: 500, T: 20, fyChord: 355, d: 200, t: 10, fyBrace: 355, thetaDeg: 25, g: 0,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: 100, mipSdKnm: 10, mopSdKnm: 5);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.True);
				Assert.That(r.ThetaLimitingDeg, Is.EqualTo(30.0));
				Assert.That(r.BetaLimiting, Is.EqualTo(0.4).Within(1e-12), "beta is inside its range and stays");
				Assert.That(r.GammaLimiting, Is.EqualTo(12.5).Within(1e-12), "gamma is inside its range and stays");
				Assert.That(r.SinTheta, Is.EqualTo(Math.Sin(25.0 * Math.PI / 180.0)).Within(1e-12), "the report shows the actual theta");

				Assert.That(Kn(r.NRdActual), Is.EqualTo(3506.09).Within(0.01), "N_Rd at 25 deg");
				Assert.That(Kn(r.NRdLimiting), Is.EqualTo(2963.48).Within(0.01), "N_Rd at 30 deg");
				Assert.That(r.NRdLimiting / r.NRdActual, Is.EqualTo(0.84524).Within(1e-5), "sin 25 / sin 30");
				Assert.That(Knm(r.MRdIpActual), Is.EqualTo(267.576).Within(0.001));
				Assert.That(Knm(r.MRdIpLimiting), Is.EqualTo(226.165).Within(0.001));
				Assert.That(Knm(r.MRdOpActual), Is.EqualTo(183.855).Within(0.001));
				Assert.That(Knm(r.MRdOpLimiting), Is.EqualTo(155.401).Within(0.001));

				Assert.That(Kn(r.NRdWeighted), Is.EqualTo(2963.48).Within(0.01), "the lesser of the two");
				Assert.That(Knm(r.MRdIp), Is.EqualTo(226.165).Within(0.001));
				Assert.That(Knm(r.MRdOp), Is.EqualTo(155.401).Within(0.001));
				// 100 / 2963.478 + (10 / 226.165)^2 + 5 / 155.401
				Assert.That(r.UtilWeighted, Is.EqualTo(0.06787).Within(1e-5));
			});
		}

		/// <summary>
		/// Y brace in tension on D 1200 x 10 (gamma 60 > 50), d 400 x 10 (beta 0.3333), theta 45 deg, no chord stress.
		/// The limiting pass sets gamma = 50 but keeps T = 10 mm: Q_u,Y(tension) = 30 beta does not depend on gamma,
		/// so N_Rd is the same in both passes (436.56 kN); Q_u,ipb = (5 + 0.7 gamma) beta^1.2 falls by
		/// (5 + 0.7 * 50) / (5 + 0.7 * 60) = 40 / 47 = 0.85106 and Q_u,opb = 2.5 + (4.5 + 0.2 gamma) beta^2.6 by 0.96666.
		/// Recomputing T = D / (2 * 50) = 12 mm would raise N_Rd of the limiting pass by 1.44.
		/// </summary>
		[Test]
		public void LimitingPass_AboveGamma50_KeepsTheActualWallThickness()
		{
			var inp = Joint64Input.FromKn(
				D: 1200, T: 10, fyChord: 355, d: 400, t: 10, fyBrace: 355, thetaDeg: 45, g: 0,
				frK: 0.0, frY: 1.0, frX: 0.0,
				nSdKn: 100, mipSdKnm: 10, mopSdKnm: 5);
			var r = Norsok64Engine.CheckJoint(inp);

			Assert.Multiple(() =>
			{
				Assert.That(r.LimitingPassApplied, Is.True);
				Assert.That(r.GammaLimiting, Is.EqualTo(50.0));
				Assert.That(r.ThetaLimitingDeg, Is.EqualTo(45.0), "theta is inside its range and stays");
				Assert.That(Kn(r.NRdActual), Is.EqualTo(436.56).Within(0.01));
				Assert.That(Kn(r.NRdLimiting), Is.EqualTo(436.56).Within(0.01), "T is not recomputed");
				Assert.That(Knm(r.MRdIpActual), Is.EqualTo(219.613).Within(0.001));
				Assert.That(Knm(r.MRdIpLimiting), Is.EqualTo(186.905).Within(0.001));
				Assert.That(r.MRdIpLimiting / r.MRdIpActual, Is.EqualTo(40.0 / 47.0).Within(1e-9));
				Assert.That(Knm(r.MRdOpActual), Is.EqualTo(60.217).Within(0.001));
				Assert.That(Knm(r.MRdOpLimiting), Is.EqualTo(58.209).Within(0.001));
				Assert.That(r.MRdIp, Is.EqualTo(r.MRdIpLimiting), "the lesser of the two");
				Assert.That(r.MRdOp, Is.EqualTo(r.MRdOpLimiting));
			});
		}
	}
}
