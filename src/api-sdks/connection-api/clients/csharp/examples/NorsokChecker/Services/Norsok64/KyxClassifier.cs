namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// K/Y/X joint classification per NORSOK Comm. 6.4.2 (port of extract.py classify_kyx, with the
	/// allocation of decision C4).
	///
	/// Per brace: transverse force q = N_Sd·sinθ·side (+ = points away from the chord on that face).
	/// K: per chord side, the tension forces and the compression forces balance each other, K_bal =
	/// min(Σ tension |q|, Σ compression |q|). Each tension brace i and compression brace j exchange
	/// f_ij = K_bal·(|q_i|/Σ tension)·(|q_j|/Σ compression) — one number, used at both ends, so every
	/// brace force is used once. Brace i takes the K share f_ij/|q_i| with the gap of that pair (→ its
	/// own Q_g downstream); gaps do not enter the allocation. The rest of |q| is X, then Y (beam shear
	/// in the chord, so Σ(Y·q) = Σq).
	/// Optional gate: leftover ≤ gate·|q| → treat as 100 % K (NORSOK "within 10 %" wording — "should",
	/// not "shall"; default 0 = honest continuous breakdown).
	/// </summary>
	public static class KyxClassifier
	{
		public const double DefaultGate = 0.0;
		private const double Eps = 1e-9;

		/// <summary>Input geometry per brace for one load effect.</summary>
		public sealed record BraceGeom(string Name, int Side, double ThetaDeg, double NSd,
			double MipSd = 0.0, double MopSd = 0.0);

		public static List<KyxClass> Classify(IReadOnlyList<BraceGeom> bracesGeom,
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
			foreach (var sideGroup in bracesGeom.Where(b => Math.Abs(info[b.Name].Q) >= Eps)
				.GroupBy(b => b.Side >= 0))
			{
				var pos = sideGroup.Where(b => info[b.Name].Q > 0).ToList();
				var neg = sideGroup.Where(b => info[b.Name].Q < 0).ToList();
				double sumP = pos.Sum(b => info[b.Name].Q);
				double sumN = neg.Sum(b => -info[b.Name].Q);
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

			var result = new List<KyxClass>();
			foreach (var b in bracesGeom)
			{
				var me = info[b.Name];
				double qB = me.Q;
				double absQ = Math.Abs(qB);
				if (absQ < Eps)
				{
					result.Add(new KyxClass
					{
						Name = b.Name, NSd = me.NSd, MipSd = me.MipSd, MopSd = me.MopSd,
						QTrans = qB, FrK = 0, FrX = 0, FrY = 0, Note = "no transverse force",
					});
					continue;
				}

				var comps = kComponents[b.Name];
				double balancedK = comps.Sum(k => k.Q);
				double leftover = Math.Max(absQ - balancedK, 0.0);

				// --- gate shortcut → treat as pure K ---
				if (leftover <= gate * absQ + Eps && balancedK > Eps)
				{
					double scale = absQ / balancedK;
					foreach (var kc in comps) kc.Frac *= scale;   // rescale so frK sums to 1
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

				// --- X = leftover balanced by OPPOSITE-side braces (through the chord) ---
				double oppCapacity = bracesGeom
					.Where(o => o.Name != b.Name && info[o.Name].Side != me.Side)
					.Sum(o => Math.Abs(info[o.Name].Q));
				double x = Math.Min(leftover, oppCapacity);
				double y = leftover - x;                            // leftover → beam shear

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
			return result;
		}
	}
}
