using System.IO;
using Newtonsoft.Json.Linq;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// Layer 3: facts about the four benchmark models that follow from the recorded API responses
	/// alone, checked against what the app reads from them. Every expected value is derived here from
	/// the recorded JSON by hand (catalogue sizes, vector algebra), never taken from the code under
	/// test. No utilisation, classification or chord stress is asserted.
	///
	/// The recording is replayed through the real 26.1 client (<see cref="RecordedApiServer"/>), so
	/// the app's own reading code produces the joint input.
	/// </summary>
	[TestFixture]
	public class RecordedModelFactsTests
	{
		/// <summary>The service stores the section outline as single-precision floats (r = 0.08415000152587891 for D 168.3), so D, T and their ratios agree to ~2e-8, not to double precision.</summary>
		private const double RelTol = 1e-6;

		private static readonly Dictionary<string, (double D, double T)> Catalogue = new()
		{
			["CHS457,16"] = (457.0, 16.0),
			["CHS273,12"] = (273.0, 12.0),
			["CHS168.3/8.0"] = (168.3, 8.0),
			["CHS88.9/5.0"] = (88.9, 5.0),
			["CHS114.3/6.3"] = (114.3, 6.3),
		};

		private static JToken Json(string model, string file) =>
			JToken.Parse(File.ReadAllText(Path.Combine(RecordedApiServer.RecordedDir(model), file)));

		private static IEnumerable<TestCaseData> ModelConnections() => Connections(false);

		private static IEnumerable<TestCaseData> Connections(bool onlyInEquilibrium)
		{
			foreach (string model in RecordedModel.All)
			{
				var dir = Path.Combine(AppContext.BaseDirectory, "TestData", "recorded", model);
				foreach (var con in (JArray)JToken.Parse(File.ReadAllText(Path.Combine(dir, "connections.json"))))
				{
					int id = (int)con["id"]!;
					if (onlyInEquilibrium && !(bool)Json(model, $"connections_{id}_load-effects_get-load-settings.json")["loadsInEquilibrium"]!)
						continue;
					yield return new TestCaseData(model, id).SetName($"{model}/CON{id}");
				}
			}
		}

		private static IEnumerable<TestCaseData> ConnectionsInEquilibrium() => Connections(true);

		private static double[] V(JToken v) => new[] { (double)v["x"]!, (double)v["y"]!, (double)v["z"]! };
		private static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
		private static double[] Add(double[] a, double[] b) => new[] { a[0] + b[0], a[1] + b[1], a[2] + b[2] };
		private static double[] Mul(double[] a, double s) => new[] { a[0] * s, a[1] * s, a[2] * s };
		private static double[] Cross(double[] a, double[] b) =>
			new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };
		private static double Norm(double[] a) => Math.Sqrt(Dot(a, a));

		private static string SectionName(string model, int sectionId) =>
			(string)((JArray)Json(model, "materials_cross-sections.json")).First(c => (int)c["id"]! == sectionId)["name"]!;

		[TestCaseSource(nameof(ModelConnections))]
		public async Task Replay_UsesOnlyRecordedCalls_AndReadsAbsoluteLoads(string model, int conId)
		{
			using var m = await RecordedModel.OpenAsync(model);
			var joint = await m.ReadJointAsync(conId);

			Assert.That(m.Server.Misses, Is.Empty, "the app made a call the recording does not hold");
			Assert.That(m.Server.Requests.Any(r => r.EndsWith($"/connections/{conId}/load-effects?isPercentage=false")),
				"load effects must be requested with isPercentage=false");
			Assert.That(joint.AllLoadEffects, Is.Not.Empty);
			Assert.That(joint.AllLoadEffects.All(le => !le.IsPercentage), "recorded load effects are absolute values");
			Assert.That(m.Server.ServiceVersion, Is.EqualTo("26.1.0.5973"));
			Assert.That(m.Server.RecordedOn, Is.EqualTo("2026-12-03"));
		}

		[TestCase(RecordedModel.K)]
		[TestCase(RecordedModel.X)]
		[TestCase(RecordedModel.TY)]
		[TestCase(RecordedModel.TYUnitTest)]
		public async Task TubeDimensions_EqualTheCatalogueValuesOfTheRecordedSections(string model)
		{
			using var m = await RecordedModel.OpenAsync(model);
			var sections = (JArray)Json(model, "materials_cross-sections.json");

			var steel = (JArray)Json(model, "materials_steel.json");

			Assert.That(m.SectionMap.Count, Is.EqualTo(sections.Count));
			Assert.Multiple(() =>
			{
				foreach (var cs in sections)
				{
					string name = (string)cs["name"]!;
					int id = (int)cs["id"]!;
					var (d, t) = Catalogue[name];
					var info = m.SectionMap[id];
					Assert.That(info.IsCHS, Is.True, $"{model}/{name} is a tube");
					Assert.That(info.D, Is.EqualTo(d).Within(1e-4), $"{model}/{name} D [mm]");
					Assert.That(info.T, Is.EqualTo(t).Within(1e-4), $"{model}/{name} T [mm]");

					// f_y and f_u are those of the steel material the section names (walls up to 40 mm take fy and fu)
					string material = (string)cs["definition"]!["materialName"]!;
					var steelOfSection = steel.Single(s => (string)s["name"]! == material);
					Assert.That(t, Is.LessThanOrEqualTo(40.0), $"{model}/{name} rig: the thick-wall values do not apply");
					Assert.That(info.MaterialName, Is.EqualTo(material), $"{model}/{name} material name");
					Assert.That(info.MaterialNote, Is.Null, $"{model}/{name} material found");
					Assert.That(info.Fy, Is.EqualTo((double)steelOfSection["fy"]!), $"{model}/{name} f_y [Pa]");
					Assert.That(info.Fu, Is.EqualTo((double)steelOfSection["fu"]!), $"{model}/{name} f_u [Pa]");

					// a parametric section states D and t itself, in metres, apart from its geometry
					if (cs["definition"]!["dimensions"] is JArray dims)
					{
						double dimD = (double)dims.First(x => (string)x["name"]! == "D")["value"]! * 1000;
						double dimT = (double)dims.First(x => (string)x["name"]! == "t")["value"]! * 1000;
						Assert.That(dimD, Is.EqualTo(d).Within(1e-9), $"{model}/{name} catalogue D vs definition");
						Assert.That(dimT, Is.EqualTo(t).Within(1e-9), $"{model}/{name} catalogue T vs definition");
					}
				}
			});
		}

		[TestCaseSource(nameof(ModelConnections))]
		public async Task MemberSections_CarryTheDimensionsOfTheirRecordedCrossSection(string model, int conId)
		{
			using var m = await RecordedModel.OpenAsync(model);
			var joint = await m.ReadJointAsync(conId);
			var rawMembers = (JArray)Json(model, $"connections_{conId}_members.json");

			Assert.That(joint.Members.Count, Is.EqualTo(rawMembers.Count));
			Assert.Multiple(() =>
			{
				foreach (var raw in rawMembers)
				{
					var member = joint.Members.Single(x => x.Id == (int)raw["id"]!);
					var (d, t) = Catalogue[SectionName(model, (int)raw["crossSectionId"]!)];
					Assert.That(member.Section.D, Is.EqualTo(d).Within(1e-4), $"{model}/CON{conId}/{member.Name} D");
					Assert.That(member.Section.T, Is.EqualTo(t).Within(1e-4), $"{model}/CON{conId}/{member.Name} T");
				}
			});
		}

		[TestCaseSource(nameof(ModelConnections))]
		public async Task BraceTheta_Beta_Gamma_FollowFromTheRecordedAxesAndSections(string model, int conId)
		{
			using var m = await RecordedModel.OpenAsync(model);
			var joint = await m.ReadJointAsync(conId);
			var rawMembers = (JArray)Json(model, $"connections_{conId}_members.json");
			var chordRaw = rawMembers.Single(x => (bool)x["isContinuous"]!);
			var (bigD, bigT) = Catalogue[SectionName(model, (int)chordRaw["crossSectionId"]!)];
			var chordAxis = V(chordRaw["position"]!["axisX"]!);

			var topo = joint.BuildTopology();
			var braces = rawMembers.Where(x => !(bool)x["isContinuous"]!).ToList();
			Assert.That(braces, Is.Not.Empty);

			int compared = 0;
			Assert.Multiple(() =>
			{
				foreach (var raw in braces)
				{
					string name = (string)raw["name"]!;
					var (d, t) = Catalogue[SectionName(model, (int)raw["crossSectionId"]!)];
					double theta = Math.Acos(Math.Abs(Dot(V(raw["position"]!["axisX"]!), chordAxis))) * 180.0 / Math.PI;
					double beta = d / bigD;
					double gamma = bigD / (2 * bigT);

					var meta = topo.BracesMeta.SingleOrDefault(b => b.Name == name);
					Assert.That(meta, Is.Not.Null, $"{model}/CON{conId}/{name} meta");
					Assert.That(meta!.ThetaDeg, Is.EqualTo(theta).Within(1e-6), $"{model}/CON{conId}/{name} theta");
					Assert.That(meta.Beta, Is.EqualTo(beta).Within(RelTol * beta), $"{model}/CON{conId}/{name} beta");

					var rowsOfBrace = topo.JointChecks.Select(le => (le, row: le.Rows.SingleOrDefault(r => r.Name == name))).ToList();
					Assert.That(rowsOfBrace.Count(x => x.row is { Skipped: false }), Is.GreaterThan(0),
						$"{model}/CON{conId}/{name} was checked in at least one load effect; skipped: "
						+ string.Join(" | ", rowsOfBrace.Select(x => x.row?.Reason).Where(x => x != null).Distinct()));

					foreach (var (le, row) in rowsOfBrace)
					{
						if (row == null || row.Skipped) continue;
						compared++;
						string ctx = $"{model}/CON{conId}/LE{le.Id}/{name}";
						Assert.That(row.Inputs!.ThetaDeg, Is.EqualTo(theta).Within(1e-6), $"{ctx} theta in the engine input");
						Assert.That(row.Inputs.D * 1000, Is.EqualTo(bigD).Within(1e-4), $"{ctx} D");
						Assert.That(row.Inputs.T * 1000, Is.EqualTo(bigT).Within(1e-4), $"{ctx} T");
						Assert.That(row.Inputs.d * 1000, Is.EqualTo(d).Within(1e-4), $"{ctx} d");
						Assert.That(row.Inputs.t * 1000, Is.EqualTo(t).Within(1e-4), $"{ctx} t");
						Assert.That(row.Engine!.Beta, Is.EqualTo(beta).Within(RelTol * beta), $"{ctx} beta");
						Assert.That(row.Engine.Gamma, Is.EqualTo(gamma).Within(RelTol * gamma), $"{ctx} gamma");
					}
				}
			});
			Assert.That(compared, Is.GreaterThan(0), "rows were compared");
		}

		/// <summary>
		/// Residual of one recorded load effect as the member-forces skill defines it: every loading
		/// in the global frame, its moment taken about the node (0,0,0), the plain sum. The application
		/// point of a loading is the member origin for an ended member and the foot of the node on the
		/// axis for a continuous one; all members of the recordings are forcesIn=node.
		/// </summary>
		private static (double[] F, double[] M) Residual(JArray rawMembers, JToken le)
		{
			double[] sumF = { 0, 0, 0 }, sumM = { 0, 0, 0 };
			foreach (var ml in (JArray)le["memberLoadings"]!)
			{
				var mem = rawMembers.Single(x => (int)x["id"]! == (int)ml["memberId"]!);
				Assert.That((string)mem["model"]!["forcesIn"]!, Is.EqualTo("node"), "recorded members are loaded in the node");
				var p = mem["position"]!;
				double[] ax = V(p["axisX"]!), ay = V(p["axisY"]!), az = V(p["axisZ"]!), origin = V(p["origin"]!);
				var s = ml["sectionLoad"]!;
				double[] f = Add(Add(Mul(ax, (double)s["n"]!), Mul(ay, (double)s["vy"]!)), Mul(az, (double)s["vz"]!));
				double[] ms = Add(Add(Mul(ax, (double)s["mx"]!), Mul(ay, (double)s["my"]!)), Mul(az, (double)s["mz"]!));
				double[] at = (bool)mem["isContinuous"]!
					? Add(origin, Mul(ax, -Dot(origin, ax) / Dot(ax, ax)))
					: origin;
				sumF = Add(sumF, f);
				sumM = Add(sumM, Add(ms, Cross(at, f)));
			}
			return (sumF, sumM);
		}

		[TestCaseSource(nameof(ConnectionsInEquilibrium))]
		public async Task NodeEquilibrium_ResidualIsNil_WhereTheModelSaysLoadsAreInEquilibrium(string model, int conId)
		{
			var rawMembers = (JArray)Json(model, $"connections_{conId}_members.json");
			var les = (JArray)Json(model, $"connections_{conId}_load-effects__isPercentage=false.json");
			Assert.That(les, Is.Not.Empty);

			using var m = await RecordedModel.OpenAsync(model);
			var joint = await m.ReadJointAsync(conId);
			Assert.That(joint.LoadsInEquilibrium, Is.True, "the replay reads the same load settings");
			var topo = joint.BuildTopology();

			int compared = 0;
			Assert.Multiple(() =>
			{
				foreach (var le in les)
				{
					var (f, mo) = Residual(rawMembers, le);
					string ctx = $"{model}/CON{conId}/LE{(int)le["id"]!}";
					Assert.That(Norm(f), Is.LessThan(1000.0), $"{ctx} force residual [N]");
					Assert.That(Norm(mo), Is.LessThan(1000.0), $"{ctx} moment residual [N.m]");

					if (!(bool)le["active"]!) continue;
					var row = topo.Equilibrium.SingleOrDefault(r => r.Id == (int)le["id"]!);
					Assert.That(row, Is.Not.Null, $"{ctx} the app computed a residual for every active load effect");
					compared++;
					Assert.That(row!.SumF.Norm, Is.EqualTo(Norm(f)).Within(1e-6), $"{ctx} app force residual");
					Assert.That(row.SumM.Norm, Is.EqualTo(Norm(mo)).Within(1e-6), $"{ctx} app moment residual");
				}
			});
			Assert.That(compared, Is.EqualTo(les.Count(x => (bool)x["active"]!)), "every active load effect was compared");
			Assert.That(compared, Is.GreaterThan(0));
		}

		[Test]
		public void NodeEquilibrium_Oracle_SeesALoadEffectThatDoesNotBalance()
		{
			// K_CONNECTION CON2 is stored with loadsInEquilibrium=false: M2 carries 1000 kN that nothing balances
			var settings = (JObject)Json(RecordedModel.K, "connections_2_load-effects_get-load-settings.json");
			Assert.That((bool)settings["loadsInEquilibrium"]!, Is.False);

			var rawMembers = (JArray)Json(RecordedModel.K, "connections_2_members.json");
			var le = ((JArray)Json(RecordedModel.K, "connections_2_load-effects__isPercentage=false.json")).First(x => (int)x["id"]! == 1);
			var (f, _) = Residual(rawMembers, le);

			Assert.That(Norm(f), Is.GreaterThan(100_000.0));
		}
	}
}
