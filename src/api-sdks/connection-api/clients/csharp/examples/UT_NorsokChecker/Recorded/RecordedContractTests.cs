using System.IO;
using Newtonsoft.Json.Linq;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// The app against an independent §6.4 implementation: 25 joints, each with the result that
	/// implementation gives for every brace and load case (TestData/contract/expected_results.json,
	/// governing variant A, in its own tolerances). The joints are replayed from responses recorded
	/// from service 26.1.1.2809, the version the contract was generated on.
	///
	/// The expected values are never edited by hand. A deliberate change of a rule needs a new verification
	/// of the affected cases, and that verification must be independent of this app.
	/// </summary>
	[TestFixture]
	public class RecordedContractTests
	{
		private static readonly JObject Contract = JObject.Parse(File.ReadAllText(
			Path.Combine(AppContext.BaseDirectory, "TestData", "contract", "expected_results.json")));

		private static double Tol(string key) => (double)Contract["meta"]!["tolerance"]![key]!;

		// M13 LC01: the contract still splits the outer braces' K nearest gap first; under the decided
		// rule (each brace's K is shared among the partners on the opposite sense in proportion to their
		// forces) the contract's author recomputed these shares. Every other value of the case stands.
		private static readonly Dictionary<(string Model, string Lc, string Brace), (Dictionary<string, double> K, double Y, double X)> Decided = new()
		{
			[("M13_Fig62e_KT", "LC01_fig62e", "A")] = (new() { ["C"] = 0.996627 }, 0.003373, 0.0),
			[("M13_Fig62e_KT", "LC01_fig62e", "B")] = (new() { ["C"] = 0.996627 }, 0.003373, 0.0),
			[("M13_Fig62e_KT", "LC01_fig62e", "C")] = (new() { ["B"] = 0.335582, ["A"] = 0.664418 }, 0.0, 0.0),
		};

		private static IEnumerable<string> Models() => Contract["models"]!.Select(m => (string)m["id"]!);

		[TestCaseSource(nameof(Models))]
		public async Task EveryBraceAndLoadCaseMatchesTheContract(string model)
		{
			var spec = Contract["models"]!.Single(m => (string)m["id"]! == model);
			using var recorded = await RecordedModel.OpenAsync(model);
			var joint = await recorded.ReadJointAsync(recorded.Connections.First().Id);
			var topo = joint.BuildTopology();

			var differences = new List<string>();
			int assessed = 0, notAssessed = 0;
			foreach (var lc in spec["load_cases"]!)
			{
				string lcName = (string)lc["name"]!;
				var le = topo.JointChecks.FirstOrDefault(x => x.Name == lcName);
				foreach (var (brace, e) in ((JObject)lc["expected"]!).Properties().Select(p => (p.Name, p.Value)))
				{
					string ctx = $"{lcName} {brace}";
					var row = le?.Rows.FirstOrDefault(r => r.Name == brace);
					if ((string)e["expected_tool_status"]! == "NOT_ASSESSED")
					{
						notAssessed++;
						if (topo.Verdict.Status != "ERROR" && row is { Skipped: false })
							differences.Add($"{ctx}: assessed, the contract says NOT ASSESSED");
						continue;
					}
					if (row == null || row.Skipped)
					{
						if (IsUnloaded(e) && row != null)
							continue;   // the contract prints PASS 0; the app skips a brace with no force
						differences.Add($"{ctx}: not checked ({row?.Reason ?? "missing"})");
						continue;
					}
					assessed++;
					Compare(model, lcName, brace, e, row, differences.Add);
				}
			}

			Assert.Multiple(() =>
			{
				Assert.That(recorded.Server.Misses, Is.Empty, "rig: the app made a call the recording does not hold");
				Assert.That(assessed + notAssessed, Is.GreaterThan(0), "rig: the case was compared");
				Assert.That(notAssessed > 0, Is.EqualTo((bool)spec["expect_not_assessed"]!), "rig: NOT ASSESSED rows as the contract declares");
				Assert.That(differences, Is.Empty, model);
			});
		}

		private static bool IsUnloaded(JToken e) =>
			(double)e["loads"]!["N_kN"]! == 0 && (double)e["loads"]!["M_ip_kNm"]! == 0 && (double)e["loads"]!["M_op_kNm"]! == 0;

		private static void Compare(string model, string lc, string brace, JToken e, JointCheckRow row, Action<string> diff)
		{
			double rel = Tol("relative"), uc = Tol("UC_absolute"), share = Tol("share_absolute");
			string ctx = $"{lc} {brace}";
			void Check(string what, bool ok, object expected, object got)
			{
				if (!ok) diff($"{ctx} {what}: expected {expected}, got {got}");
			}
			static bool Rel(double? expected, double got, double tol) =>
				expected is double x && (Math.Abs(x - got) <= tol * Math.Max(Math.Abs(x), Math.Abs(got)) || Math.Abs(x - got) < 1e-6);

			var a = e["variants"]!["A"]!;
			string status = row.Passed && !row.ChordOverstressed ? "PASS" : "FAIL";
			Check("status", status == (string)e["expected_tool_status"]!, e["expected_tool_status"]!, status);

			// The brace frame's in-plane normal points the other way round in the contract (the plane
			// normal is fixed to +Y there, ex x ey here), so M_ip carries the opposite sign. N-004 gives
			// sigma_mz no sign, and the contract keeps one sign for both senses of the chord moment
			// (M17a LC05/LC06 B2). Eq (6.57) takes M_ip squared and A^2 takes sigma_mz squared: no check
			// depends on the sense.
			var loads = e["loads"]!;
			double n = (double)loads["N_kN"]!, mip = (double)loads["M_ip_kNm"]!, mop = (double)loads["M_op_kNm"]!;
			Check("N", Math.Abs(n - row.Inputs!.NSd / 1e3) <= 1e-3 * Math.Max(1, Math.Abs(n)), n, row.Inputs.NSd / 1e3);
			Check("|M_ip|", Math.Abs(Math.Abs(mip) - Math.Abs(row.Inputs.MipSd / 1e3)) <= 1e-3 * Math.Max(1, Math.Abs(mip)), mip, row.Inputs.MipSd / 1e3);
			Check("M_op", Math.Abs(mop - row.Inputs.MopSd / 1e3) <= 1e-3 * Math.Max(1, Math.Abs(mop)), mop, row.Inputs.MopSd / 1e3);

			var st = e["chord_stress_MPa"]!;
			foreach (var (key, got, signed) in new[] { ("sa", row.ChordStress!.SigmaA, true), ("smy", row.ChordStress.SigmaMy, true), ("smz", row.ChordStress.SigmaMz, false) })
			{
				double x = (double)st[key]!, g = got / 1e6;
				Check("sigma " + key, Math.Abs(signed ? x - g : Math.Abs(x) - Math.Abs(g)) <= Math.Max(1e-3 * Math.Abs(x), 0.01), x, g);
			}

			var expK = new Dictionary<string, double>();
			double expY = 0, expX = 0;
			if (Decided.TryGetValue((model, lc, brace), out var decided))
				(expK, expY, expX) = decided;
			else
				foreach (var c in e["classification"]!)
				{
					double s = (double)c["share"]!;
					switch ((string)c["class"]!)
					{
						case "K": expK[(string)c["partner"]!] = expK.GetValueOrDefault((string)c["partner"]!) + s; break;
						case "Y": expY += s; break;
						case "X": expX += s; break;
					}
				}
			var cls = row.Classification!;
			var gotK = cls.KComponents.GroupBy(k => k.Partner).ToDictionary(g => g.Key, g => g.Sum(k => k.Frac));
			Check("K share", Math.Abs(expK.Values.Sum() - cls.FrK) <= share, expK.Values.Sum(), cls.FrK);
			Check("Y share", Math.Abs(expY - cls.FrY) <= share, expY, cls.FrY);
			Check("X share", Math.Abs(expX - cls.FrX) <= share, expX, cls.FrX);
			Check("K partners",
				expK.Where(p => p.Value > share).Select(p => p.Key).OrderBy(x => x).SequenceEqual(gotK.Where(p => p.Value > share).Select(p => p.Key).OrderBy(x => x))
				&& expK.All(p => Math.Abs(p.Value - gotK.GetValueOrDefault(p.Key)) <= share),
				string.Join(",", expK.Select(p => $"{p.Key}:{p.Value:F4}")), string.Join(",", gotK.Select(p => $"{p.Key}:{p.Value:F4}")));

			// No axial force: the contract has no N_Rd, the app 0. A chord stressed past yield: the
			// contract has no UC, the app +inf; both FAIL, which the status above already holds.
			var gov = a["governing"]!;
			double? nRd = gov["N_Rd"]!.Type == JTokenType.Null ? null : (double)gov["N_Rd"]!;
			Check("N_Rd", nRd == null ? row.NRdWeighted == 0 : Rel(nRd, row.NRdWeighted, rel), nRd ?? 0, row.NRdWeighted);
			Check("M_y,Rd", Rel((double)gov["My_Rd"]!, row.MRdIp * 1e3, rel), gov["My_Rd"]!, row.MRdIp * 1e3);
			Check("M_z,Rd", Rel((double)gov["Mz_Rd"]!, row.MRdOp * 1e3, rel), gov["Mz_Rd"]!, row.MRdOp * 1e3);
			double? expUc = a["UC"]!.Type == JTokenType.Null ? null : (double)a["UC"]!;
			Check("UC", expUc == null ? double.IsPositiveInfinity(row.Util) : Math.Abs(expUc.Value - row.Util) <= uc, expUc ?? double.PositiveInfinity, row.Util);
			Check("limiting pass", (a["limiting"]!.Type != JTokenType.Null) == row.Engine!.LimitingPassApplied,
				a["limiting"]!.Type != JTokenType.Null, row.Engine.LimitingPassApplied);
		}
	}
}
