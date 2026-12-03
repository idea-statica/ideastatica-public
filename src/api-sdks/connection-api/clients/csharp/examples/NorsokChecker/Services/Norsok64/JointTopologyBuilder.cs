using IdeaStatiCa.Api.Connection.Model;

namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// Joint-topology analysis — faithful port of extract.py build_connection's analytical core
	/// (chord identification, joint-plane RANSAC fit, per-brace θ/side/eccentricity, toe-to-toe gaps,
	/// assumption gate) plus the per-LE pipeline: STEP 2 brace forces → STEP 3 K/Y/X classification →
	/// STEP 4-prep chord stresses → STEP 4 §6.4 checks. The visual members2d/3d blocks are not ported.
	/// WORK POINT (node) = the GLOBAL ORIGIN (0,0,0), always (verified law, extract.py:773).
	/// </summary>
	public sealed class JointTopologyBuilder
	{
		// assumption-check tolerances (NORSOK + layer-1 policy) — mirror extract.py:18-38
		public const double CoplanarWarnDeg = 5.0;
		public const double CoplanarMaxDeg = 15.0;
		public const double ParallelMinThetaDeg = 5.0;
		public const double OutOfPlaneOffsetMm = 5.0;
		public const double EccAlongChordFrac = 0.25;
		public const double PlaneFitTolDeg = 2.0;
		public const double CoplanarEvalDeg = 15.0;

		private readonly double _oopTolMm;
		private readonly double _planeTolDeg;
		private readonly double _coplanarTolDeg;
		private readonly double _kyxGate;
		private readonly Action<string>? _log;

		public JointTopologyBuilder(double oopTolMm = OutOfPlaneOffsetMm, double planeTolDeg = PlaneFitTolDeg,
			double coplanarTolDeg = CoplanarEvalDeg, double kyxGate = KyxClassifier.DefaultGate,
			Action<string>? log = null)
		{
			_oopTolMm = oopTolMm;
			_planeTolDeg = planeTolDeg;
			_coplanarTolDeg = coplanarTolDeg;
			_kyxGate = kyxGate;
			_log = log;
		}

		/// <summary>
		/// Chord = the continuous member with the largest diameter. Port of identify_chord.
		///
		/// The bearing flag is deliberately NOT a criterion: it decides which member carries the
		/// others in the FE model, and the user may set it on any member — including a brace. It
		/// says nothing about which member is the chord. §6.4 means a through member, so continuity
		/// decides and the diameter breaks ties. Measured on the python side (25dbb877): with the
		/// bearing flag on a brace, every θ/β/γ/gap referenced the wrong member and the joint was
		/// rejected as out of scope; with continuity deciding, the same joint checks out.
		/// </summary>
		public static (JointMemberData? Chord, List<string> Warnings) IdentifyChord(IReadOnlyList<JointMemberData> members)
		{
			var warns = new List<string>();
			if (members.Count == 0)
				return (null, new List<string> { "No members in this connection — nothing to identify as a chord." });

			var continuous = members.Where(m => m.IsContinuous).ToList();

			JointMemberData chord;
			if (continuous.Count > 0)
			{
				chord = continuous.OrderByDescending(m => m.Section.D ?? 0).First();
				if (continuous.Count > 1)
					warns.Add($"{continuous.Count} continuous members — chord taken as the largest Ø.");
			}
			else
			{
				// no through member at all — reported as an error downstream; pick something so the
				// rest of the topology can still be built and its other gates can report too
				warns.Add("No continuous member (chord must be continuous).");
				chord = members.OrderByDescending(m => m.Section.D ?? 0).First();
			}

			return (chord, warns);
		}

		/// <summary>Build the full topology + per-LE analysis for one connection.</summary>
		public JointTopology Build(IReadOnlyList<JointMemberData> members, IEnumerable<ConLoadEffect>? loadEffects)
		{
			var topo = new JointTopology { PlaneFitTolDeg = Math.Max(0.0, _planeTolDeg) };
			var (chord, warns) = IdentifyChord(members);
			if (chord == null)
			{
				topo.Verdict = new TopologyVerdict
				{
					Status = "ERROR", Errors = warns.Select(GateMessage.Plain).ToList(),
				};
				return topo;
			}
			topo.Chord = chord;
			topo.Braces = members.Where(m => m.Id != chord.Id).ToList();

			Vec3 node = Vec3.Zero;                          // work point = global origin, always
			Vec3 ex = chord.AxisX.Unit();
			var secC = chord.Section;

			// ---- joint plane: X = chord axis (fixed); in-plane Y = robust RANSAC fit through brace dirs ----
			Vec3 fallbackEy = Math.Abs(Vec3.Dot(ex, new Vec3(0, 0, 1))) < 0.99
				? Vec3.Cross(new Vec3(0, 0, 1), ex).Unit()
				: new Vec3(0, 1, 0);

			Vec3? PerpOf(JointMemberData b)
			{
				Vec3 bd = JointForceResolver.EffDir(b).Unit();
				Vec3 perp = bd - ex * Vec3.Dot(bd, ex);     // component across the chord
				return perp.Norm > 1e-6 ? perp.Unit() : null;
			}

			var perps = topo.Braces
				.Select(b => (Brace: b, Perp: PerpOf(b)))
				.Where(t => t.Perp != null)
				.Select(t => (t.Brace, Perp: t.Perp!.Value))
				.ToList();

			Vec3 ey;
			double planeSpread = 0.0;
			if (perps.Count > 0)
			{
				double tol = Math.Max(0.0, _planeTolDeg);
				double DevDeg(Vec3 nCand, JointMemberData b)
				{
					Vec3 bd = JointForceResolver.EffDir(b).Unit();
					return Math.Asin(Math.Clamp(Math.Abs(Vec3.Dot(bd, nCand)), 0.0, 1.0)) * 180.0 / Math.PI;
				}

				// try each brace's perp as the seed plane; count inliers
				((int Count, double NegTot) Score, List<Vec3> Inliers, Vec3 NCand)? best = null;
				foreach (var (bseed, pseed) in perps)
				{
					Vec3 nCand = Vec3.Cross(ex, pseed).Unit();
					if (nCand.Norm < 1e-9) continue;
					var inl = perps.Where(t => DevDeg(nCand, t.Brace) <= tol).ToList();
					double tot = inl.Sum(t => DevDeg(nCand, t.Brace));
					var score = (inl.Count, -tot);
					if (best == null || score.CompareTo(best.Value.Score) > 0)
						best = (score, inl.Select(t => t.Perp).ToList(), nCand);
				}
				int nInliers = best?.Score.Count ?? 0;

				List<Vec3> inlierPerps;
				if (perps.Count == 1)
				{
					inlierPerps = new List<Vec3> { perps[0].Perp };
					topo.PlaneFitBasis = $"single brace {perps[0].Brace.Name}";
				}
				else if (nInliers >= 2)
				{
					inlierPerps = best!.Value.Inliers;
					// The tolerance travels as PlaneFitTolDeg, a number the view typesets — it used to
					// be formatted into this sentence as "2deg", ASCII, in a document that typesets
					// every other symbol.
					topo.PlaneFitBasis = $"{nInliers} coplanar braces";
				}
				else
				{
					// no pair within FIT tolerance → closest pair (or all braces on a tie / no valid pair)
					var pairs = new List<(double Dev, JointMemberData Bi, JointMemberData Bj, Vec3 Pi, Vec3 Pj)>();
					for (int i = 0; i < perps.Count; i++)
						for (int j = i + 1; j < perps.Count; j++)
						{
							Vec3 nIj = Vec3.Cross(ex, perps[i].Perp);
							if (nIj.Norm < 1e-9) continue;
							nIj = nIj.Unit();
							pairs.Add((DevDeg(nIj, perps[j].Brace), perps[i].Brace, perps[j].Brace,
								perps[i].Perp, perps[j].Perp));
						}
					if (pairs.Count > 0)
					{
						pairs.Sort((a, b) => a.Dev.CompareTo(b.Dev));
						double d0 = pairs[0].Dev;
						var tied = pairs.Where(p => Math.Abs(p.Dev - d0) <= 1e-6).ToList();
						if (tied.Count > 1)
						{
							inlierPerps = perps.Select(t => t.Perp).ToList();
							topo.PlaneFitBasis = "all braces (tie on closest pair)";
							topo.PlaneWarn = new GateMessage(GateKind.PlaneTie, Value: d0, Limit: tol, Count: tied.Count);
						}
						else
						{
							var p0 = pairs[0];
							inlierPerps = new List<Vec3> { p0.Pi, p0.Pj };
							topo.PlaneFitBasis = $"closest pair {p0.Bi.Name}-{p0.Bj.Name}";
							topo.PlaneWarn = new GateMessage(GateKind.PlanePair, p0.Bi.Name, p0.Bj.Name,
								Value: p0.Dev, Limit: tol);
						}
					}
					else
					{
						inlierPerps = perps.Select(t => t.Perp).ToList();
						topo.PlaneFitBasis = "all braces (no valid pair)";
						topo.PlaneWarn = new GateMessage(GateKind.PlaneNoPair);
					}
				}

				// final in-plane Y = dominant direction (SVD Vt[0] equivalent) of sign-aligned inlier perps
				(ey, planeSpread) = DominantDirection(inlierPerps);
				ey = (ey - ex * Vec3.Dot(ey, ex)).Unit();
				Vec3 nTmp = Vec3.Cross(ex, ey).Unit();
				topo.PlaneOutliers = topo.Braces
					.Where(b => Math.Asin(Math.Clamp(Math.Abs(Vec3.Dot(JointForceResolver.EffDir(b).Unit(), nTmp)), 0, 1))
						* 180.0 / Math.PI > tol)
					.Select(b => b.Name).ToList();
			}
			else
			{
				ey = fallbackEy;
				topo.PlaneFitBasis = "no brace (fallback orientation)";
			}
			Vec3 nPlane = Vec3.Cross(ex, ey).Unit();
			topo.Ex = ex; topo.Ey = ey; topo.NPlane = nPlane; topo.PlaneSpread = planeSpread;

			// ---- per-brace geometry helpers (ports of the nested closures) ----
			double Theta(JointMemberData m)
			{
				Vec3 bd = JointForceResolver.EffDir(m).Unit();
				double ang = Math.Acos(Math.Clamp(Vec3.Dot(ex, bd), -1.0, 1.0)) * 180.0 / Math.PI;
				return ang <= 90 ? ang : 180 - ang;
			}
			int BraceSide(JointMemberData m)
			{
				Vec3 d3 = JointForceResolver.EffDir(m).Unit();
				Vec3 dp = d3 - nPlane * Vec3.Dot(d3, nPlane);
				if (dp.Norm < 1e-9) return 1;
				return Vec3.Dot(dp.Unit(), ey) >= 0 ? 1 : -1;
			}

			double rChord = (secC.D ?? 0) / 2.0 / 1000.0;   // chord radius (m): feet land on the SURFACE

			// Each brace in its OWN plane (chord axis + brace axis), with its true θ: the axis lands on the
			// chord surface at R along the brace's across-the-chord direction, and the toes sit half a foot
			// either side of the landing. Only the chord-axis coordinates leave this function, so the gap
			// is measured along the chord axis whatever the planes of the two braces.
			(double Landing, double Foot) LandingAndFoot(JointMemberData m)
			{
				Vec3 bd = JointForceResolver.EffDir(m).Unit();
				Vec3 o = m.Origin - node;
				double ox = Vec3.Dot(o, ex);
				double dDiam = (m.Section.D ?? 0) / 1000.0;
				if (PerpOf(m) is not Vec3 perp) return (ox, dDiam / 2);
				double sinTh = Vec3.Dot(bd, perp);
				double landing = ox + (rChord - Vec3.Dot(o, perp)) / sinTh * Vec3.Dot(bd, ex);
				double foot = sinTh > 1e-3 ? dDiam / 2 / sinTh : dDiam / 2;
				return (landing, foot);
			}

			// WHERE THE EVALUATION PLANE SITS: on the CHORD, not on the work point.
			//
			// The plane's DIRECTIONS are the fit's (ex, ey, nPlane above) and are unchanged. What is
			// derived here is its POSITION: the chord's own eccentricity along the plane normal.
			//
			// This is the whole of the CON16 defect. The out-of-plane distance used to be measured
			// from the plane through the node — |ecc_brace·n| — so a joint whose members all carry
			// the same eccentricity (the braces staying perfectly coplanar, their common plane
			// merely displaced) read as EVERY brace being out of plane, and the connection was
			// rejected without a single check running.
			//
			// Two invariances the node-relative form did not have, both measured:
			//   • a RIGID translation of the whole joint must change nothing. Verified on CON17 (a
			//     copy of CON8 displaced 40 mm along its plane normal, chord included): every term
			//     below cancels and the distance is 0.
			//   • moving the CHORD by −e must read the same as moving every brace by +e. Those are
			//     the same physical joint modelled from opposite ends; the old form gave them
			//     opposite verdicts (+40 mm → ERROR, −40 mm → passed).
			//
			// EccVec, not Origin: for a CONTINUOUS chord, Origin is a distant point on the axis
			// rather than the node, while EccVec is the offsets in the member's own frame. Measured
			// on CON17 — EccVec·nPlane gives +40.0 mm for the continuous chord as well.
			double chordOffN = Vec3.Dot(JointForceResolver.EccVec(chord), nPlane);
			topo.PlaneOffsetM = chordOffN;

			// §6.4.2: brace planes within ±15° of each other count as one plane. The angle is taken between
			// the PLANES of two braces about the chord axis, pairwise over every pair (opposite chord
			// sides included — a plane has no sense, so 180° apart reads 0°). It is not the angle of a
			// brace axis to the fitted plane, which is smaller than the plane angle by sin θ.
			var planeNormals = topo.Braces
				.Select(b => (Brace: b, N: Vec3.Cross(ex, JointForceResolver.EffDir(b).Unit())))
				.Where(t => t.N.Norm > 1e-9)
				.Select(t => (t.Brace, N: t.N.Unit()))
				.ToList();
			var planeDevById = topo.Braces.ToDictionary(b => b.Id, _ => 0.0);
			for (int i = 0; i < planeNormals.Count; i++)
				for (int j = i + 1; j < planeNormals.Count; j++)
				{
					double ang = PlaneAngleDeg(planeNormals[i].N, planeNormals[j].N);
					var (bi, bj) = (planeNormals[i].Brace, planeNormals[j].Brace);
					planeDevById[bi.Id] = Math.Max(planeDevById[bi.Id], ang);
					planeDevById[bj.Id] = Math.Max(planeDevById[bj.Id], ang);
					if (topo.WidestPlanePair == null || ang > topo.WidestPlanePair.Deg)
						topo.WidestPlanePair = new BracePlaneAngle(bi.Name, bj.Name, ang);
				}

			// braces meta (β from chord D; ecc decomposed against the joint frame)
			foreach (var b in topo.Braces)
			{
				var sb = b.Section;
				topo.BracesMeta.Add(new BraceMeta
				{
					Name = b.Name, Section = sb,
					ThetaDeg = Theta(b),
					Beta = (sb.D is > 0 && secC.D is > 0) ? sb.D / secC.D : null,
					CoplanarDevDeg = planeDevById[b.Id],
					OopOffsetM = Math.Abs(Vec3.Dot(JointForceResolver.EccVec(b), nPlane) - chordOffN),
					EccAlongM = Vec3.Dot(JointForceResolver.EccVec(b), ex),
					IsCHS = sb.IsCHS,
					Side = BraceSide(b),
				});
			}

			// gaps between braces on the SAME chord face — every pair, adjacency flagged (Fig 6-6 / Fig 6-2)
			topo.GapBraces = topo.Braces.Where(b => !b.IsContinuous).ToList();
			if (topo.GapBraces.Count >= 2)
			{
				// A gap needs three diameters: the chord's (where the feet land) and both braces'
				// (how wide each foot is). Any one missing makes the number arithmetic on a
				// default, not a measurement — see BraceGap.Known.
				bool chordDKnown = secC.D is > 0;
				var groups = new Dictionary<int, List<(string Name, double Landing, double Foot, bool DKnown)>>
					{ [1] = new(), [-1] = new() };
				foreach (var b in topo.GapBraces)
				{
					var (lnd, ft) = LandingAndFoot(b);
					groups[BraceSide(b)].Add((b.Name, lnd, ft, b.Section.D is > 0));
				}
				foreach (var (sd, items) in groups)
				{
					if (items.Count < 2) continue;
					items.Sort((a, b) => a.Landing.CompareTo(b.Landing));   // order along the chord
					for (int i = 0; i < items.Count; i++)
						for (int j = i + 1; j < items.Count; j++)
						{
							var a = items[i]; var c = items[j];
							topo.Gaps.Add(new BraceGap
							{
								A = a.Name, B = c.Name,
								GapM = (c.Landing - c.Foot) - (a.Landing + a.Foot),  // toe-to-toe
								Side = sd, Adjacent = j == i + 1,
								Known = chordDKnown && a.DKnown && c.DKnown,
							});
						}
				}
			}

			var les = (loadEffects ?? Enumerable.Empty<ConLoadEffect>()).ToList();

			// assumption gate (non-blocking); plane-fit warning + adjacent-overlap errors folded in
			// after. les is read BEFORE this, not after, because the verdict now depends on whether
			// the connection carries any load at all.
			//
			// null load effects mean "not supplied" and raise nothing; an EMPTY list means the
			// connection genuinely has none, which is an error. The geometry gate tests pass null
			// deliberately — they judge the member arrangement and have no load data to give.
			topo.Verdict = ClassifyAssumptions(chord, secC, topo.Braces, topo.BracesMeta, rChord * 2.0, warns,
				topo.WidestPlanePair);
			FinalizeVerdict(topo, loadEffects == null ? -1 : les.Count);

			// coplanarity evaluation against the finished plane (decoupled 15° NORSOK tolerance)
			topo.Coplanar = topo.BracesMeta.All(bm => bm.CoplanarDevDeg <= _coplanarTolDeg);
			topo.EvalOutliers = topo.BracesMeta.Where(bm => bm.CoplanarDevDeg > _coplanarTolDeg)
				.Select(bm => bm.Name).ToList();

			var sideByName = topo.GapBraces.ToDictionary(b => b.Name, BraceSide);
			var thetaByName = topo.GapBraces.ToDictionary(b => b.Name, Theta);

			// STEP 1: node equilibrium — the self-check that the forces, axes, levers and
			// eccentricities were read correctly. Runs over ALL members (the chord included), not
			// just the braces, because the chord is what balances them.
			//
			// NodeEquilibrium was verified against the python oracle by the unit tests all along
			// (NodeEquilibrium_MatchesPythonReference) but had no caller in the APP, so the residual
			// the python sheet puts in front of the engineer was never computed at runtime.
			topo.Equilibrium = JointForceResolver.NodeEquilibrium(members, les, node);

			// STEP 2: per-LE brace forces resolved into the joint plane
			foreach (var le in les)
			{
				var loadsByMember = (le.MemberLoadings ?? new List<ConLoadEffectMemberLoad>())
					.Where(ml => ml.SectionLoad != null)
					.GroupBy(ml => ml.MemberId)
					.ToDictionary(g => g.Key, g => g.First().SectionLoad!);
				var rows = topo.GapBraces.Select(b =>
				{
					var row = JointForceResolver.BraceForceInPlane(b,
						loadsByMember.TryGetValue(b.Id, out var sl) ? sl : null, ex, nPlane);
					row.Side = sideByName[b.Name];
					return row;
				}).ToList();
				topo.BraceForces.Add(new PerLoadEffect<BraceForceRow> { Id = le.Id, Name = le.Name ?? "", Rows = rows });
			}

			// STEP 4-prep: per-LE chord stresses at each brace footprint (avg of Begin/End, NORSOK p.31)
			foreach (var le in les)
			{
				var (fAvg, mAvg, _) = JointForceResolver.ChordAvgLoad(chord, le);
				var sides = JointForceResolver.ChordSideLoads(chord, le);
				var rows = topo.GapBraces.Select(b =>
				{
					var (_, nb) = JointForceResolver.BraceSubplaneNormal(b, ex, nPlane);
					var st = JointForceResolver.ChordStressAtBrace(fAvg, mAvg, ex, secC, nb, sideByName[b.Name], sides);
					st.Name = b.Name;
					return st;
				}).ToList();
				topo.ChordStresses.Add(new PerLoadEffect<ChordStressRow> { Id = le.Id, Name = le.Name ?? "", Rows = rows });
			}

			// STEP 3: per-LE K/Y/X classification from the transverse-force balance
			foreach (var leForces in topo.BraceForces)
			{
				var geom = leForces.Rows.Select(r => new KyxClassifier.BraceGeom(
					r.Name, sideByName.GetValueOrDefault(r.Name, 1),
					thetaByName.GetValueOrDefault(r.Name, 90.0), r.NSd, r.Mip, r.Mop)).ToList();
				topo.Classification.Add(new PerLoadEffect<KyxClass>
				{
					Id = leForces.Id, Name = leForces.Name,
					Rows = KyxClassifier.Classify(geom, topo.Gaps, _kyxGate),
				});
			}

			topo.Verdict.Notes.AddRange(GapNotes(topo, (secC.D ?? 0.0) / 1000.0));

			// STEP 4: NORSOK §6.4 check per brace per LE
			topo.JointChecks = JointCheckOrchestrator.RunAll(topo);
			return topo;
		}

		/// <summary>Below this a K gap is under the §6.4.1 recommended minimum for simple K joints (mm).</summary>
		public const double KGapMinMm = 50.0;

		/// <summary>
		/// §6.4.1: "The gap for simple K-joints should be larger than 50 mm and less than D". A detailing
		/// recommendation, not a validity limit, so it only produces a note. One note per brace pair whose
		/// gap carries a K share in at least one load effect (after the proportional K allocation that may
		/// be a far gap too). An overlap (negative gap) is the Overlap error, not a note. A value on a
		/// limit is within it, to the same 1e-6 tolerance as <see cref="RangeLimits"/>.
		/// </summary>
		internal static List<GateMessage> GapNotes(JointTopology topo, double chordDiameterM)
		{
			const double tolMm = 1e-6;
			var carriesK = new HashSet<(string, string)>();
			foreach (var le in topo.Classification)
				foreach (var row in le.Rows)
					foreach (var kc in row.KComponents)
						if (kc.Q > 0.0 && kc.GapM != null)
							carriesK.Add(string.CompareOrdinal(row.Name, kc.Partner) <= 0
								? (row.Name, kc.Partner) : (kc.Partner, row.Name));

			var notes = new List<GateMessage>();
			foreach (var g in topo.Gaps.Where(g => g.Known && carriesK.Contains(
				string.CompareOrdinal(g.A, g.B) <= 0 ? (g.A, g.B) : (g.B, g.A))))
			{
				double gMm = g.GapM * 1000.0;
				if (gMm >= 0.0 && gMm < KGapMinMm - tolMm)
					notes.Add(new GateMessage(GateKind.KGapSmall, g.A, g.B, Value: g.GapM, Limit: KGapMinMm / 1000.0));
				else if (chordDiameterM > 0 && gMm > chordDiameterM * 1000.0 + tolMm)
					notes.Add(new GateMessage(GateKind.KGapLarge, g.A, g.B, Value: g.GapM, Limit: chordDiameterM));
			}
			return notes;
		}

		/// <summary>The angle between two planes given by their unit normals, in degrees, 0-90.</summary>
		internal static double PlaneAngleDeg(Vec3 n1, Vec3 n2)
			=> Math.Atan2(Vec3.Cross(n1, n2).Norm, Math.Abs(Vec3.Dot(n1, n2))) * 180.0 / Math.PI;

		/// <summary>
		/// Dominant direction of a set of (sign-aligned) unit vectors + the out-of-plane scatter —
		/// equivalent of extract.py's SVD Vt[0] / S[1] over the inlier perp matrix. Computed as the
		/// principal eigenvector of Σ vᵢvᵢᵀ via power iteration (deterministic: seeded by the aligned mean).
		/// </summary>
		internal static (Vec3 Dir, double Spread) DominantDirection(IReadOnlyList<Vec3> vectors)
		{
			if (vectors.Count == 0) return (Vec3.Zero, 0.0);
			Vec3 refV = vectors[0];
			var aligned = vectors.Select(v => Vec3.Dot(v, refV) >= 0 ? v : -v).ToList();
			if (aligned.Count == 1) return (aligned[0].Unit(), 0.0);

			// S = Σ v vᵀ (3×3 symmetric)
			double sxx = 0, sxy = 0, sxz = 0, syy = 0, syz = 0, szz = 0;
			foreach (var v in aligned)
			{
				sxx += v.X * v.X; sxy += v.X * v.Y; sxz += v.X * v.Z;
				syy += v.Y * v.Y; syz += v.Y * v.Z; szz += v.Z * v.Z;
			}
			Vec3 Mul(Vec3 v) => new(
				sxx * v.X + sxy * v.Y + sxz * v.Z,
				sxy * v.X + syy * v.Y + syz * v.Z,
				sxz * v.X + syz * v.Y + szz * v.Z);

			// power iteration from the aligned mean (positive dot with every row → never orthogonal)
			Vec3 mean = aligned.Aggregate(Vec3.Zero, (acc, v) => acc + v);
			Vec3 v1 = mean.Unit();
			for (int i = 0; i < 100; i++) v1 = Mul(v1).Unit();
			// canonical sign: align with the mean (same rule as the python reference after its SVD)
			if (Vec3.Dot(v1, mean) < 0) v1 = -v1;
			double lambda1 = Vec3.Dot(Mul(v1), v1);

			// deflate and iterate for the 2nd eigenvalue → spread = sqrt(λ2) (2nd singular value)
			Vec3 MulDeflated(Vec3 v) => Mul(v) - v1 * (lambda1 * Vec3.Dot(v1, v));
			Vec3 seed = Math.Abs(v1.X) < 0.9 ? new Vec3(1, 0, 0) : new Vec3(0, 1, 0);
			Vec3 v2 = (seed - v1 * Vec3.Dot(seed, v1)).Unit();
			for (int i = 0; i < 100; i++)
			{
				var next = MulDeflated(v2);
				if (next.Norm < 1e-15) { v2 = Vec3.Zero; break; }
				v2 = next.Unit();
			}
			double lambda2 = v2.Norm > 0 ? Math.Max(0.0, Vec3.Dot(MulDeflated(v2), v2)) : 0.0;
			return (v1, Math.Sqrt(lambda2));
		}

		/// <summary>Hard-ERROR vs soft-WARNING assumption gate. Port of classify_assumptions.</summary>
		private TopologyVerdict ClassifyAssumptions(JointMemberData chord, JointSectionInfo secC,
			IReadOnlyList<JointMemberData> braces, IReadOnlyList<BraceMeta> bracesMeta,
			double dChordM, IReadOnlyList<string> chordWarns, BracePlaneAngle? widestPlanePair)
		{
			var errors = new List<GateMessage>();
			var warnings = new List<GateMessage>();

			// gaps: a negative ADJACENT gap = overlap joint, out of the 6.4 gap rules → hard ERROR
			// (non-adjacent negative just means an intermediate brace sits between them)
			// note: called after topo.Gaps is populated via the outer instance — passed through field below

			// §6.4 needs EXACTLY ONE through chord, and that is two separate gates: at least one
			// continuous member, and at most one. Both are hard errors — with none there is no chord
			// to check against; with several the chord is an arbitrary pick and every θ/β/γ/gap would
			// be referenced to it.
			//
			// Decided on the member set, not by matching the wording of a warning. The previous
			// `w.Contains("continuous member")` happened to catch the plural message too, but only
			// because the singular is a substring of it — rewording either would silently have turned
			// an error into a warning.
			// chord + braces is the whole member set here, and the chord was picked from the
			// continuous ones when there were any (see IdentifyChord)
			int continuousCount = (chord.IsContinuous ? 1 : 0) + braces.Count(m => m.IsContinuous);
			if (continuousCount == 0)
				errors.Add(GateMessage.Plain("No continuous member — §6.4 needs a through chord."));
			else if (continuousCount > 1)
				errors.Add(GateMessage.Plain($"{continuousCount} continuous members — the chord is ambiguous. "
					+ "This tool assesses one through member per joint (an internal rule, not a §6.4 limit)."));

			foreach (var w in chordWarns)
			{
				// the chord-count gates above decide this explicitly, on the member set
				if (w.Contains("continuous member")) continue;
				warnings.Add(GateMessage.Plain(w));
			}

			// forces input mode — only Node / Position supported (we know where the force acts)
			if (chord.ForcesIn != ConMemberForcesInEnum.Node && chord.ForcesIn != ConMemberForcesInEnum.Position)
				errors.Add(GateMessage.Plain($"{chord.Name}: unsupported forces input '{chord.ForcesIn}' (only node/position)."));
			foreach (var b in braces)
				if (b.ForcesIn != ConMemberForcesInEnum.Node && b.ForcesIn != ConMemberForcesInEnum.Position)
					errors.Add(GateMessage.Plain($"{b.Name}: unsupported forces input '{b.ForcesIn}' (only node/position)."));

			// every member must be a tubular section whose D/T are known — two separate reasons to
			// refuse it, reported apart (see JointSectionInfo.RejectReason). Saying "not CHS" about
			// a tube whose dimensions merely could not be read sent the reader after the wrong
			// problem.
			string? chordWhy = secC.RejectReason(chord.Name ?? "Chord");
			if (chordWhy != null)
				errors.Add(GateMessage.Plain(chordWhy));
			foreach (var bm in bracesMeta)
			{
				string? braceWhy = bm.Section.RejectReason(bm.Name ?? "brace");
				if (braceWhy != null)
					errors.Add(GateMessage.Plain(braceWhy));
			}

			if (braces.Count == 0)
				errors.Add(GateMessage.Plain("No brace (chord only)."));

			foreach (var bm in bracesMeta)
			{
				if (bm.ThetaDeg < ParallelMinThetaDeg)
					errors.Add(new GateMessage(GateKind.ThetaParallel, bm.Name, Value: bm.ThetaDeg));
				// Measured from the plane through the CHORD AXIS — the message (GateMessage.Render)
				// says so. THE COMPARISON IS IN MILLIMETRES; the record carries metres and whoever
				// shows it picks the unit.
				double oopMm = bm.OopOffsetM * 1000.0;
				if (oopMm > _oopTolMm)
					errors.Add(new GateMessage(GateKind.OutOfPlane, bm.Name,
						Value: bm.OopOffsetM, Limit: _oopTolMm / 1000.0));
				if (dChordM > 0)
				{
					double e = Math.Abs(bm.EccAlongM);
					// D/4 from Figure 6-1 — a tool tolerance, not a §6.4 limit; the message says so.
					if (e > EccAlongChordFrac * dChordM)
						warnings.Add(new GateMessage(GateKind.EccAlongChord, bm.Name,
							Value: e, Limit: EccAlongChordFrac * dChordM));
				}
				if (bm.Beta is double beta && !RangeLimits.BetaInRange(beta))
					warnings.Add(new GateMessage(GateKind.BetaOutside, bm.Name, Value: beta));
				double th = bm.ThetaDeg;
				if (!RangeLimits.ThetaInRange(th) && th >= ParallelMinThetaDeg)
					warnings.Add(new GateMessage(GateKind.ThetaOutside, bm.Name, Value: th));
			}

			if (widestPlanePair is { } wp)
			{
				if (wp.Deg > CoplanarMaxDeg)
					errors.Add(new GateMessage(GateKind.OffPlaneError, wp.A, wp.B, Value: wp.Deg, Limit: CoplanarMaxDeg));
				else if (wp.Deg > CoplanarWarnDeg)
					warnings.Add(new GateMessage(GateKind.OffPlaneWarn, wp.A, wp.B, Value: wp.Deg, Limit: CoplanarWarnDeg));
			}

			if (secC.D is > 0 && secC.T is > 0)
			{
				double g = secC.D.Value / (2 * secC.T.Value);
				if (!RangeLimits.GammaInRange(g))
					warnings.Add(new GateMessage(GateKind.GammaOutside, Value: g));
			}

			var verdict = new TopologyVerdict { Errors = errors, Warnings = warnings };
			verdict.Status = errors.Count > 0 ? "ERROR" : warnings.Count > 0 ? "WARNING" : "OK";
			return verdict;
		}

		/// <summary>Adds the plane-fit warning + adjacent-overlap errors that need the built gaps/plane.</summary>
		internal static void FinalizeVerdict(JointTopology topo, int loadEffectCount = -1)
		{
			// No load effect at all is a hard ERROR, and it has to be said out loud.
			//
			// Every check in §6.4 divides a design action by a resistance, so with nothing applied
			// every utilisation is 0 — and a joint reporting 0 % on every brace reads as an
			// excellent result, not as one that was never loaded. The gates above cannot catch it:
			// they judge GEOMETRY, and a joint can be geometrically perfect and carry no load.
			//
			// loadEffectCount defaults to -1 = "not stated" so the existing callers and tests that
			// finalize a verdict without load data are unaffected.
			if (loadEffectCount == 0)
				topo.Verdict.Errors.Insert(0, GateMessage.Plain(
					"No load effect on this connection — nothing to check. Every utilisation would "
					+ "be 0 %, which is not a pass."));

			if (topo.PlaneWarn != null)
				topo.Verdict.Warnings.Insert(0, topo.PlaneWarn);
			// Known: a gap computed without one of its diameters is not evidence of an overlap.
			// The joint is still not checked — the missing diameter is reported by the section
			// gates, which is the true reason — but it is no longer accused of a geometry it
			// does not have. See BraceGap.Known.
			// An overlap joint is a TOOL limit, not the standard's — GateMessage.Render says why.
			foreach (var g in topo.Gaps.Where(g => g.Adjacent && g.Known && g.GapM < 0))
				topo.Verdict.Errors.Insert(0, new GateMessage(GateKind.Overlap, g.A, g.B, Value: g.GapM));
			topo.Verdict.Status = topo.Verdict.Errors.Count > 0 ? "ERROR"
				: topo.Verdict.Warnings.Count > 0 ? "WARNING" : "OK";
		}
	}
}
