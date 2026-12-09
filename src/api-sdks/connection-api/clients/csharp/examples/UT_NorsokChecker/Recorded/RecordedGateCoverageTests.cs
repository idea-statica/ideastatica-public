using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// The gate-coverage model (reference/verification_scripts/GATE COVERAGE/gate_coverage.ideaCon, one
	/// connection per input condition) replayed from its recording: each connection gets the verdict it
	/// was built for, a rejected joint gets no check, and two placements of the same joint check the same.
	/// </summary>
	[TestFixture]
	public class RecordedGateCoverageTests
	{
		private const string Model = "GATE_COVERAGE";

		private const string Overlap46 = "Overlap M4-M6", Overlap73 = "Overlap M7-M3", Overlap17 = "Overlap M1-M7";
		private const string NotTube = "M3: IPE100 is not a circular tube";

		/// <summary>Connection, verdict, and every error and warning as kind and members (the sentence for <see cref="GateKind.Text"/>).</summary>
		private static IEnumerable<TestCaseData> Expected()
		{
			TestCaseData Case(string con, string status, params string[] gates) =>
				new TestCaseData(con, status, gates).SetName($"{{m}}({con})");

			yield return Case("CON1", "OK");
			yield return Case("CON2", "ERROR", NotTube);
			yield return Case("CON3", "ERROR", "OutOfPlane M6");
			yield return Case("CON4", "ERROR", Overlap46, "OutOfPlane M6");
			yield return Case("CON5", "ERROR", Overlap46, Overlap73, Overlap17, "OutOfPlane M6", "ThetaParallel M7", "OffPlaneError M1-M3");
			yield return Case("CON6", "ERROR", Overlap46, Overlap73, Overlap17, "No continuous member", "OutOfPlane M6", "ThetaParallel M7", "OffPlaneError M1-M3");
			yield return Case("CON7", "ERROR", Overlap46, "2 continuous members", "OutOfPlane M6", "OffPlaneError M1-M3");
			yield return Case("CON8", "OK");
			yield return Case("CON9", "ERROR", "M2: IPE100 is not a circular tube");
			yield return Case("CON11", "WARNING", "ThetaOutside M1");
			yield return Case("CON12", "WARNING", "AxialEccentricity M1");
			yield return Case("CON13", "WARNING", "OffPlaneWarn M1-M6");
			yield return Case("CON14", "ERROR", "OffPlaneError M1-M4");
			yield return Case("CON15", "OK");
			yield return Case("CON16", "OK");
			yield return Case("CON17", "OK");
			yield return Case("CON18", "ERROR", "OutOfPlane M1", "OutOfPlane M3", "OutOfPlane M4", "OutOfPlane M5", "OutOfPlane M6");
			yield return Case("CON19", "ERROR", "M3: forces in 'Position' are not supported");
			yield return Case("CON20", "ERROR", "M3: forces in 'Bolts' are not supported");
			yield return Case("CON21", "ERROR", "M3: forces in 'SelectedMemberFace' are not supported");
		}

		[TestCaseSource(nameof(Expected))]
		public async Task EachConnectionGetsTheVerdictItWasBuiltFor(string con, string status, string[] gates)
		{
			using var model = await RecordedModel.OpenAsync(Model);
			var joint = await model.ReadJointAsync(model.Connections.Single(c => c.Name == con).Id);
			var (topo, results) = Run(joint.Members, joint.ActiveLoadEffects);

			Assert.Multiple(() =>
			{
				Assert.That(model.Server.Misses, Is.Empty, "rig: the app made a call the recording does not hold");
				Assert.That(joint.ActiveLoadEffects, Is.Not.Empty, "rig: the connection has active load effects");
				Assert.That(topo.Verdict.Status, Is.EqualTo(status), con);
				Assert.That(topo.Verdict.Errors.Concat(topo.Verdict.Warnings).Select(m => Signature(m, gates)), Is.EquivalentTo(gates), con);
			});
			AssertAssessedOnlyWhenNotRejected(topo, results, con);
		}

		/// <summary>
		/// CON10 is the chord alone. Its load effects still reference the deleted braces: a 26.1.0-26.1.2
		/// service answers them 404 (so they are not in the recording) and the app goes on without them,
		/// a 26.1.3 service answers them. Either way the joint is rejected.
		/// </summary>
		[Test]
		public async Task AChordWithNoBraceIsRejected()
		{
			using var model = await RecordedModel.OpenAsync(Model);
			int id = model.Connections.Single(c => c.Name == "CON10").Id;
			var members = await model.ReadMembersAsync(id);
			List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect>? loadEffects = null;
			try { loadEffects = (await model.ReadJointAsync(id)).ActiveLoadEffects; }
			catch (IdeaStatiCa.ConnectionApi.Client.ApiException) { }
			var (topo, results) = Run(members, loadEffects);

			Assert.Multiple(() =>
			{
				Assert.That(model.Server.Misses, loadEffects == null
						? Has.Count.EqualTo(1).And.All.Contain($"/connections/{id}/load-effects")
						: Is.Empty,
					"rig: the only call the recording may lack is CON10's load effects");
				Assert.That(members.Count(m => m.IsContinuous), Is.EqualTo(1), "rig: CON10 has its chord");
				Assert.That(topo.Verdict.Status, Is.EqualTo("ERROR"));
				Assert.That(topo.Verdict.Errors.Select(e => e.ToString()), Has.Some.StartsWith("No brace"));
			});
			AssertAssessedOnlyWhenNotRejected(topo, results, "CON10");
		}

		/// <summary>
		/// CON17 is CON16 turned in space and moved along the joint-plane normal; its load effects are
		/// CON16's turned with it by Recorded/build_gate_coverage.py. Everything measured in the joint
		/// plane must be the same; what differs by construction is the plane offset and each member's
		/// loading in its own axes. CON17's axes were entered by hand, so the two agree to 5e-6, not to
		/// machine precision; a frame mistake moves a result by its whole size.
		/// </summary>
		[Test]
		public async Task TheSameJointTurnedAndMovedInSpaceGivesTheSameChecks()
		{
			using var model = await RecordedModel.OpenAsync(Model);
			var a = await model.ReadJointAsync(model.Connections.Single(c => c.Name == "CON16").Id);
			var b = await model.ReadJointAsync(model.Connections.Single(c => c.Name == "CON17").Id);
			var (ta, ra) = Run(a.Members, a.ActiveLoadEffects);
			var (tb, rb) = Run(b.Members, b.ActiveLoadEffects);

			var axes = a.Members.Select(m => (m.Name, m.AxisX)).Zip(b.Members.Select(m => (m.Name, m.AxisX)));
			Assert.Multiple(() =>
			{
				Assert.That(b.Members.Select(m => m.Name), Is.EqualTo(a.Members.Select(m => m.Name)), "rig: the same members");
				Assert.That(axes.Min(p => Vec3.Dot(p.First.AxisX, p.Second.AxisX)), Is.LessThan(0.9), "rig: the members are turned");
				Assert.That(Math.Abs(ta.PlaneOffsetM - tb.PlaneOffsetM), Is.GreaterThan(0.01), "rig: the joint plane is moved");
				Assert.That(ta.Verdict.Status, Is.EqualTo("OK"), "rig: the joint is assessed");
			});

			int numbers = JsonSame.Assert(JsonSame.Node(ra), JsonSame.Node(rb), "results", relative: 1e-5);
			Assert.That(numbers, Is.GreaterThan(500), "rig: the comparison is not vacuous");
		}

		private static (JointTopology Topology, List<NorsokFormulaResult> Results) Run(
			List<JointMemberData> members, List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect>? loadEffects)
		{
			JointTopology? topo = null;
			var results = new List<NorsokFormulaResult>();
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(members, loadEffects, results, 0.0, t => topo = t);
			return (topo!, results);
		}

		private static void AssertAssessedOnlyWhenNotRejected(JointTopology topo, List<NorsokFormulaResult> results, string con)
		{
			var assessed = results.Where(r => !r.NotAssessed && !r.IsNote).ToList();
			if (topo.Verdict.Status == "ERROR")
				Assert.Multiple(() =>
				{
					Assert.That(assessed, Is.Empty, $"{con}: a rejected joint gets no check");
					Assert.That(results.Count(r => r.NotAssessed), Is.EqualTo(topo.Verdict.Errors.Count), $"{con}: one row per unmet condition");
				});
			else
				Assert.That(assessed.Count(r => r.JointDetail != null), Is.GreaterThan(0), $"{con}: the joint is checked");
		}

		/// <summary>Kind and members; a <see cref="GateKind.Text"/> sentence as the expected start it begins with.</summary>
		private static string Signature(GateMessage m, string[] expected)
		{
			if (m.Kind != GateKind.Text)
				return $"{m.Kind} {m.Member}" + (m.Partner.Length > 0 ? $"-{m.Partner}" : "");
			string text = m.ToString();
			return expected.FirstOrDefault(text.StartsWith) ?? text;
		}
	}
}
