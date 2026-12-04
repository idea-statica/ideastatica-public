namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// K/Y/X joint classification per NORSOK Comm. 6.4.2 (derived from extract.py classify_kyx; the
	/// allocation is decision C4).
	///
	/// Per brace: transverse force q = N_Sd·sinθ·side (+ = points away from the chord on that face).
	/// K: per chord side, the tension forces and the compression forces balance each other, K_bal =
	/// min(Σ tension |q|, Σ compression |q|). Each tension brace i and compression brace j exchange
	/// f_ij = K_bal·(|q_i|/Σ tension)·(|q_j|/Σ compression) — one number, used at both ends, so every
	/// brace force is used once. Brace i takes the K share f_ij/|q_i| with the gap of that pair (→ its
	/// own Q_g downstream); gaps do not enter the allocation.
	/// X (decision F5): what a brace has left after its own K goes through the chord to a brace on the
	/// OPPOSITE side whose force acts against it (opposite q: tension with tension, compression with
	/// compression), allocated the same proportional way from the leftovers, in one pool per sign of q:
	/// X_bal = min(Σ leftover on one side, Σ leftover of the opposite sign on the other),
	/// x_ij = X_bal·(lo_i/Σlo_side1)·(lo_j/Σlo_side2). Forces acting the same way on the chord are beam
	/// shear. Y = the rest, so Σ(Y·q) = Σq.
	/// Optional gate: leftover ≤ gate·|q| → treat as 100 % K (NORSOK "within 10 %" wording — "should",
	/// not "shall"; default 0 = honest continuous breakdown).
	/// </summary>
	public static class KyxClassifier
	{
		public const double DefaultGate = 0.0;
		private const double Eps = 1e-9;
		private const double RelEps = 1e-9;

		/// <summary>Input geometry per brace for one load effect.</summary>
		public sealed record BraceGeom(string Name, int Side, double ThetaDeg, double NSd,
			double MipSd = 0.0, double MopSd = 0.0);

		public static List<KyxClass> Classify(IReadOnlyList<BraceGeom> bracesGeom,
			IReadOnlyList<BraceGap> gaps, double gate = DefaultGate)
			=> Allocate(bracesGeom, gaps, gate).Rows;

		/// <summary>
		/// <see cref="Classify"/> and, beside the per-brace rows, the joint-level numbers they came
		/// from — the sums, balances and left-overs a reader needs to redo the shares by hand.
		/// </summary>
		public static (List<KyxClass> Rows, KyxAllocation Allocation) Allocate(IReadOnlyList<BraceGeom> bracesGeom,
			IReadOnlyList<BraceGap> gaps, double gate = DefaultGate)
		{
			// transverse (perpendicular-to-chord) force WITH sign, per brace
			var info = bracesGeom.ToDictionary(b => b.Name, b =>
			{
				double th = (b.ThetaDeg) * Math.PI / 180.0;
				double q = b.NSd * Math.Sin(th) * (b.Side >= 0 ? 1.0 : -1.0);
				return (Q: q, b.Side, b.NSd, b.ThetaDeg, b.MipSd, b.MopSd);
			});

			// gap lookup by unordered name pair
			var gapOf = new Dictionary<(string, string), double>();
			foreach (var g in gaps ?? Array.Empty<BraceGap>())
			{
				gapOf[(g.A, g.B)] = g.GapM;
				gapOf[(g.B, g.A)] = g.GapM;
			}

			// --- K: per chord side, tension braces against compression braces, each force used once ---
			var kComponents = bracesGeom.ToDictionary(b => b.Name, _ => new List<KComponent>());
			var faces = new List<KyxFaceBalance>();
			foreach (var sideGroup in bracesGeom.Where(b => Math.Abs(info[b.Name].Q) >= Eps)
				.GroupBy(b => b.Side >= 0))
			{
				var pos = sideGroup.Where(b => info[b.Name].Q > 0).ToList();
				var neg = sideGroup.Where(b => info[b.Name].Q < 0).ToList();
				double sumP = pos.Sum(b => info[b.Name].Q);
				double sumN = neg.Sum(b => -info[b.Name].Q);
				bool plusFace = sideGroup.Key;
				// the allocation reports tension and compression by the sense of N, which on the
				// −ey face is the opposite of the sign of q
				double sumT = plusFace ? sumP : sumN, sumC = plusFace ? sumN : sumP;
				faces.Add(new KyxFaceBalance(plusFace ? 1 : -1, sumT, sumC,
					sumP <= Eps || sumN <= Eps ? 0.0 : Math.Min(sumP, sumN)));
				if (sumP <= Eps || sumN <= Eps) continue;
				double kBal = Math.Min(sumP, sumN);

				foreach (var i in pos)
					foreach (var j in neg)
					{
						double qi = info[i.Name].Q, qj = -info[j.Name].Q;
						double f = kBal * (qi / sumP) * (qj / sumN);
						double? gm = gapOf.TryGetValue((i.Name, j.Name), out var g) ? g : null;
						kComponents[i.Name].Add(new KComponent { Partner = j.Name, GapM = gm, Q = f, Frac = f / qi });
						kComponents[j.Name].Add(new KComponent { Partner = i.Name, GapM = gm, Q = f, Frac = f / qj });
					}
			}
			foreach (var list in kComponents.Values)
				list.Sort((x, y) => (x.GapM ?? double.PositiveInfinity).CompareTo(y.GapM ?? double.PositiveInfinity));

			var balancedKOf = new Dictionary<string, double>();
			var leftoverOf = new Dictionary<string, double>();
			var gated = new HashSet<string>();
			foreach (var b in bracesGeom)
			{
				double absQ = Math.Abs(info[b.Name].Q);
				double balancedK = kComponents[b.Name].Sum(k => k.Q);
				double leftover = absQ < Eps ? 0.0 : Math.Max(absQ - balancedK, 0.0);
				if (leftover <= RelEps * absQ) leftover = 0.0;
				balancedKOf[b.Name] = balancedK;
				leftoverOf[b.Name] = leftover;
				if (absQ >= Eps && leftover <= gate * absQ && balancedK > Eps)
					gated.Add(b.Name);
			}

			// --- X: leftovers of opposite sides whose forces act against each other, one pool per sign ---
			var xOf = bracesGeom.ToDictionary(b => b.Name, _ => 0.0);
			var xPools = new List<KyxXPool>();
			foreach (int sign in new[] { 1, -1 })
			{
				var side1 = bracesGeom.Where(b => b.Side >= 0 && XCandidate(b.Name, sign)).ToList();
				var side2 = bracesGeom.Where(b => b.Side < 0 && XCandidate(b.Name, -sign)).ToList();
				double sum1 = side1.Sum(b => leftoverOf[b.Name]);
				double sum2 = side2.Sum(b => leftoverOf[b.Name]);
				if (sum1 <= Eps || sum2 <= Eps) continue;
				double xBal = Math.Min(sum1, sum2);
				xPools.Add(new KyxXPool(sign > 0, sum1, sum2, xBal));
				foreach (var b in side1) xOf[b.Name] = xBal * (leftoverOf[b.Name] / sum1);
				foreach (var b in side2) xOf[b.Name] = xBal * (leftoverOf[b.Name] / sum2);
			}

			var result = new List<KyxClass>();
			var shares = new List<KyxBraceShare>();
			foreach (var b in bracesGeom)
			{
				var me = info[b.Name];
				double qB = me.Q;
				double absQ = Math.Abs(qB);
				if (absQ < Eps)
				{
					shares.Add(new KyxBraceShare(b.Name, b.Side >= 0 ? 1 : -1, me.NSd, me.ThetaDeg, absQ,
						me.NSd > 0, 0, 0, 0, 0, 0));
					result.Add(new KyxClass
					{
						Name = b.Name, NSd = me.NSd, MipSd = me.MipSd, MopSd = me.MopSd,
						QTrans = qB, FrK = 0, FrX = 0, FrY = 0, Note = "no transverse force",
					});
					continue;
				}

				var comps = kComponents[b.Name];
				double balancedK = balancedKOf[b.Name];
				double leftover = leftoverOf[b.Name];

				// --- gate shortcut → treat as pure K ---
				if (gated.Contains(b.Name))
				{
					double scale = absQ / balancedK;
					foreach (var kc in comps) kc.Frac *= scale;   // rescale so frK sums to 1
					shares.Add(new KyxBraceShare(b.Name, b.Side >= 0 ? 1 : -1, me.NSd, me.ThetaDeg, absQ,
						me.NSd > 0, absQ, 0, 0, 0, leftover));
					result.Add(new KyxClass
					{
						Name = b.Name, NSd = me.NSd, MipSd = me.MipSd, MopSd = me.MopSd,
						QTrans = qB, FrK = 1.0, FrX = 0, FrY = 0, KComponents = comps,
						// Two percentages, so a record rather than a sentence: whoever shows it writes
						// them in the reader's precision. (Its first form was `$"{x:P1}"` — a comma
						// decimal in a comma locale and a fixed one decimal everywhere.)
						GateNote = new GateMessage(GateKind.KGateShortcut, b.Name,
							Value: leftover / absQ, Limit: gate),
					});
					continue;
				}

				double x = xOf[b.Name];
				double y = Math.Max(leftover - x, 0.0);                            // leftover → beam shear

				shares.Add(new KyxBraceShare(b.Name, b.Side >= 0 ? 1 : -1, me.NSd, me.ThetaDeg, absQ,
					me.NSd > 0, balancedK, leftover, x, y, 0));

				var notes = new List<string>();
				if (balancedK / absQ > Eps && comps.Count == 0)
					notes.Add("K with no gap data");
				result.Add(new KyxClass
				{
					Name = b.Name, NSd = me.NSd, MipSd = me.MipSd, MopSd = me.MopSd,
					QTrans = qB,
					FrK = balancedK / absQ, FrX = x / absQ, FrY = y / absQ,
					KComponents = comps, Note = string.Join("; ", notes),
				});
			}

			double netQ = bracesGeom.Sum(b => info[b.Name].Q);
			double netY = shares.Sum(s => (info[s.Name].Q >= 0 ? 1.0 : -1.0) * s.Y);
			faces.Sort((a, b) => b.Side.CompareTo(a.Side));
			return (result, new KyxAllocation(shares, faces, xPools, netQ, netY));

			bool XCandidate(string name, int qSign)
				=> !gated.Contains(name) && leftoverOf[name] > RelEps * Math.Abs(info[name].Q) && Math.Sign(info[name].Q) == qSign;
		}
	}
}
