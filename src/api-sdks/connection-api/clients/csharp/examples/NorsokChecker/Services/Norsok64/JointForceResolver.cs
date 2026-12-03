using IdeaStatiCa.Api.Connection.Model;

namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// Ports of extract.py's force-reading recipe (verified vs IDEA unbalanced forces):
	/// member_loading_global / node_equilibrium, brace_subplane_normal / brace_force_in_plane,
	/// _chord_avg_load / chord_stress_at_brace. PURE SI throughout (N, N·m, m, Pa).
	/// </summary>
	public static class JointForceResolver
	{
		public const double EquilibriumTolForceN = 1000.0;
		public const double EquilibriumTolMomNm = 1000.0;

		/// <summary>
		/// Sign to apply to a member's axisX to get its EFFECTIVE direction (the way the body extends
		/// FROM the joint node): continuous or connectedBy=End → -1, else +1. Port of eff_dir_sign.
		/// </summary>
		public static double EffDirSign(JointMemberData m) =>
			(m.IsContinuous || m.ConnectedBy == ConMemberConnectedByEnum.End) ? -1.0 : 1.0;

		/// <summary>Effective direction the member body extends from the node (unit).</summary>
		public static Vec3 EffDir(JointMemberData m) => (m.AxisX.Unit() * EffDirSign(m));

		/// <summary>
		/// The member's eccentricity as a GLOBAL vector = offsetEx·axisX + offsetEy·axisY + offsetEz·axisZ
		/// (offsets applied in the member's LOCAL CSYS; origin − ecc lies on the canonical axis through
		/// the node). Port of ecc_vec.
		/// </summary>
		public static Vec3 EccVec(JointMemberData m) =>
			m.AxisX * m.OffsetEx + m.AxisY * m.OffsetEy + m.AxisZ * m.OffsetEz;

		/// <summary>
		/// One member loading → (F_glob [N], M_glob about node [N·m]) in GLOBAL coords.
		/// Port of member_loading_global — see extract.py:139 for the full recipe:
		///   F = n·axisX + vy·axisY + vz·axisZ;  M_sec = mx·axisX + my·axisY + mz·axisZ
		///   application point per forcesIn (node-mode / position-mode), M = M_sec + r×F.
		/// </summary>
		public static (Vec3 F, Vec3 M) MemberLoadingGlobal(JointMemberData m, ConLoadEffectSectionLoad sl, Vec3 node)
		{
			Vec3 ax = m.AxisX, ay = m.AxisY, az = m.AxisZ;
			Vec3 F = ax * sl.N + ay * sl.Vy + az * sl.Vz;
			Vec3 Msec = ax * sl.Mx + ay * sl.My + az * sl.Mz;

			Vec3 ap;
			if (m.ForcesIn == ConMemberForcesInEnum.Position)
			{
				Vec3 axn = ax.Unit();
				Vec3 ecc = EccVec(m);
				double x = m.ModelX;
				if (m.IsContinuous)
					ap = node + axn * (-x) + ecc;                          // always -axisX
				else if (m.ConnectedBy == ConMemberConnectedByEnum.End)
					ap = node + axn * (-x) + ecc;
				else
					ap = node + axn * x + ecc;
			}
			else if (m.IsContinuous)
			{
				// node projected onto the member's axis line
				double t = Vec3.Dot(node - m.Origin, ax);
				ap = m.Origin + ax * t;
			}
			else
			{
				ap = m.Origin;                                             // origin already has ecc
			}
			Vec3 r = ap - node;
			return (F, Msec + Vec3.Cross(r, F));
		}

		/// <summary>
		/// Per-LE residual (unbalanced) force/moment at the node — self-check that forces/axes/levers are
		/// read right. PLAIN SUM (API forces are already 'member action on node'). Port of node_equilibrium.
		///
		/// Returns the residual as VECTORS, not as their magnitudes: the python reference's sheet shows
		/// the X/Y/Z components, and a magnitude cannot say which DIRECTION is out of balance. The
		/// unit tests compare the norms against the python oracle, so both forms are covered.
		/// </summary>
		public static List<NodeEquilibriumRow> NodeEquilibrium(
			IReadOnlyList<JointMemberData> members, IEnumerable<ConLoadEffect>? loadEffects, Vec3 node)
		{
			var byId = members.ToDictionary(m => m.Id);
			var outp = new List<NodeEquilibriumRow>();
			foreach (var le in loadEffects ?? Enumerable.Empty<ConLoadEffect>())
			{
				Vec3 SF = Vec3.Zero, SM = Vec3.Zero;
				foreach (var ml in le.MemberLoadings ?? new List<ConLoadEffectMemberLoad>())
				{
					if (!byId.TryGetValue(ml.MemberId, out var m) || ml.SectionLoad == null) continue;
					var (F, M) = MemberLoadingGlobal(m, ml.SectionLoad, node);
					SF += F; SM += M;
				}
				outp.Add(new NodeEquilibriumRow
				{
					Id = le.Id, Name = le.Name ?? "", SumF = SF, SumM = SM,
					Ok = SF.Norm <= EquilibriumTolForceN && SM.Norm <= EquilibriumTolMomNm,
				});
			}
			return outp;
		}

		/// <summary>
		/// The brace's OWN sub-plane normal n_b = unit(ex × brace_dir), FLIPPED so dot(n_b, n_plane) ≥ 0
		/// (consistent M_ip sign across braces). Degenerate (brace ∥ chord) falls back to n_plane.
		/// Shared by brace-force and chord-stress resolution so the two frames can never drift.
		/// Port of brace_subplane_normal.
		/// </summary>
		public static (Vec3 Bx, Vec3 Nb) BraceSubplaneNormal(JointMemberData m, Vec3 ex, Vec3 nPlane)
		{
			Vec3 bx = EffDir(m).Unit();
			Vec3 nb = Vec3.Cross(ex, bx);
			if (nb.Norm < 1e-9)
				nb = nPlane;                    // brace parallel to chord — sub-plane undefined
			nb = nb.Unit();
			if (Vec3.Dot(nb, nPlane) < 0)
				nb = -nb;                       // unify orientation across all braces
			return (bx, nb);
		}

		/// <summary>
		/// Resolve ONE brace loading into NORSOK joint-check components in the brace's own sub-plane.
		/// SECTION forces (no r×F transfer to the node, per the reference implementation's choice).
		/// Port of brace_force_in_plane.
		/// </summary>
		public static BraceForceRow BraceForceInPlane(JointMemberData m, ConLoadEffectSectionLoad? sl,
			Vec3 ex, Vec3 nPlane)
		{
			sl ??= new ConLoadEffectSectionLoad();
			Vec3 ax = m.AxisX, ay = m.AxisY, az = m.AxisZ;
			Vec3 F = ax * sl.N + ay * sl.Vy + az * sl.Vz;
			Vec3 M = ax * sl.Mx + ay * sl.My + az * sl.Mz;

			var (bx, nb) = BraceSubplaneNormal(m, ex, nPlane);

			// The brace frame, and it is deliberately RIGHT-handed: (x, y, z) = (bx, nb, ip) with
			//   x = bx  along the brace, away from the node   -> + N_Sd is tension
			//   y = nb  the joint plane's NORMAL               -> M_y = in-plane bending (eq 6.57)
			//   z = ip  IN the joint plane                     -> M_z = out-of-plane bending
			//
			// Cross(bx, nb), not Cross(nb, bx): the latter gives the same LINE with the opposite
			// sense, which makes the triple left-handed (measured: x·(y×z) = −1 on every off-axis
			// brace tried, with a tilted chord too). Flipping x instead cannot fix it — nb and ip
			// are built FROM bx and the re-orientation in BraceSubplaneNormal undoes the flip — and
			// it would invert N_Sd, breaking the tension convention that does hold.
			//
			// Safe because no result depends on this sense: M_z enters eq (6.57) as |M_z| and σ_mz
			// enters Q_f/A² squared only. The one sign that DOES change a resistance is σ_my, which
			// is built from nb (not ip) and is guarded by the signed sigma_my values in
			// LiveValidationTests' oracle.
			Vec3 ip = Vec3.Cross(bx, nb).Unit();

			return new BraceForceRow
			{
				Name = m.Name,
				NSd = Vec3.Dot(F, bx),             // + tension
				Vip = Vec3.Dot(F, ip),             // V_z — force IN the plane
				Vop = Vec3.Dot(F, nb),             // V_y — force OUT of the plane
				Mip = Vec3.Dot(M, nb),             // M_y — in-plane bending (about the normal)
				Mop = Vec3.Dot(M, ip),             // M_z — out-of-plane bending
				Mtor = Vec3.Dot(M, bx),            // torsion (excluded from 6.57)
				SubNormalDot = Vec3.Dot(nb, nPlane),

				// The INPUT, kept beside the output so the report can show the transformation rather
				// than only its result. Verbatim from the section load — the numbers the engineer
				// sees in IDEA StatiCa — with no arithmetic of any kind.
				LocalN = sl.N, LocalVy = sl.Vy, LocalVz = sl.Vz,
				LocalMx = sl.Mx, LocalMy = sl.My, LocalMz = sl.Mz,
			};
		}

		/// <summary>
		/// Average chord internal force/moment at the joint (GLOBAL) for one LE — N-004 §6.4.3.4: average of
		/// the chord loads on either side of the intersection, (End − Begin)/2 of the on-node loadings
		/// (see <see cref="ChordSideLoads"/>). The divisor is always 2: a chord end with no loading
		/// counts as zero, which is also what the service stores for it. SideCount is the number of
		/// loadings found. SECTION moments, no r×F transfer. Port of _chord_avg_load.
		/// </summary>
		public static (Vec3 Favg, Vec3 Mavg, int SideCount) ChordAvgLoad(JointMemberData chord, ConLoadEffect le)
		{
			var sides = ChordSideLoads(chord, le);
			Vec3 F = Vec3.Zero, M = Vec3.Zero;
			foreach (var (_, f, m) in sides) { F += f; M += m; }
			return (F * 0.5, M * 0.5, sides.Count);
		}

		/// <summary>
		/// The chord's loadings one by one, in global axes, labelled by the end they are defined at
		/// (Begin / End of the continuous member), as the INTERNAL force through the node. IDEA's
		/// loadings are actions on the node: +N at Begin is compression, +N at End is tension, so the
		/// Begin loading is negated (all six components) to put both sides in the same sense.
		/// What <see cref="ChordAvgLoad"/> averages — kept apart so the report can show both sides
		/// beside their mean.
		/// </summary>
		public static List<(string Label, Vec3 F, Vec3 M)> ChordSideLoads(JointMemberData chord, ConLoadEffect le)
		{
			Vec3 ax = chord.AxisX, ay = chord.AxisY, az = chord.AxisZ;
			return (le.MemberLoadings ?? new List<ConLoadEffectMemberLoad>())
				.Where(ml => ml.MemberId == chord.Id && ml.SectionLoad != null)
				.Select(ml =>
				{
					var sl = ml.SectionLoad!;
					double sign = ml.Position == ConLoadEffectPositionEnum.Begin ? -1.0 : 1.0;
					return (ml.Position.ToString(),
						(ax * sl.N + ay * sl.Vy + az * sl.Vz) * sign,
						(ax * sl.Mx + ay * sl.My + az * sl.Mz) * sign);
				})
				.ToList();
		}

		/// <summary>
		/// Chord nominal stresses at ONE brace footprint, NORSOK Qf sign convention (Pa):
		/// σ_a = N/A (+tension); σ_my = M_ip·side·R/I (+compression in footprint);
		/// σ_mz = M_op·R/I (sign irrelevant, squared in A²). Port of chord_stress_at_brace.
		/// </summary>
		public static ChordStressRow ChordStressAtBrace(Vec3 fAvg, Vec3 mAvg, Vec3 ex,
			JointSectionInfo secC, Vec3 nb, int side,
			IReadOnlyList<(string Label, Vec3 F, Vec3 M)>? sides = null)
		{
			double? dMm = secC.D, tMm = secC.T;
			if (dMm is not > 0 || tMm is not > 0)
				return new ChordStressRow { Side = side };

			// Each side resolved exactly as the average is below: N along the chord, the moments
			// onto the brace's sub-plane normal and its in-plane axis.
			Vec3 ipAxis0 = Vec3.Cross(nb, ex).Norm > 1e-9 ? Vec3.Cross(nb, ex).Unit() : Vec3.Zero;
			var sideRows = (sides ?? Array.Empty<(string, Vec3, Vec3)>())
				.Select(s => new ChordSideLoad(s.Label, Vec3.Dot(s.F, ex), Vec3.Dot(s.M, nb), Vec3.Dot(s.M, ipAxis0)))
				.ToList();

			double D = dMm.Value * 1e-3, T = tMm.Value * 1e-3;
			double di = D - 2 * T, R = D / 2.0;
			double A = Math.PI / 4.0 * (D * D - di * di);
			double I = Math.PI / 64.0 * (Math.Pow(D, 4) - Math.Pow(di, 4));
			double nChord = Vec3.Dot(fAvg, ex);
			double sigmaA = A > 0 ? nChord / A : 0.0;

			double mIp = Vec3.Dot(mAvg, nb);
			double zIp = side * R;
			double sigmaMy = I > 0 ? mIp * zIp / I : 0.0;

			Vec3 ipAxis = Vec3.Cross(nb, ex).Norm > 1e-9 ? Vec3.Cross(nb, ex).Unit() : Vec3.Zero;
			double mOp = Vec3.Dot(mAvg, ipAxis);
			double sigmaMz = I > 0 ? mOp * R / I : 0.0;

			return new ChordStressRow
			{
				SigmaA = sigmaA, SigmaMy = sigmaMy, SigmaMz = sigmaMz,
				A = A, I = I, R = R, NChord = nChord, MipChord = mIp, MopChord = mOp, Side = side,
				Sides = sideRows,
			};
		}
	}
}
