using System.IO;
using System.Text.Json.Nodes;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// One joint entered in every way the model allows
	/// (reference/verification_scripts/INPUT VARIANTS/input_variants.ideaCon, built by
	/// Recorded/build_input_variants.py, which asserts on reading back that every connection holds the
	/// same members in the same place and the same global force on every stub). Each variant must check
	/// exactly as BASE does. Numbers agree to 1e-9 relative, or 1e-6 absolute on values that are zero
	/// in BASE (a roll of 37° leaves 1e-9 Pa where BASE has 0).
	///
	/// One exception, CHORD_REVERSED: the joint-plane normal is taken as chord axis × first brace, so
	/// reversing the chord's axis reverses it. The checks do not change, but the brace moments M_ip and
	/// M_op are reported with the opposite sign and the two chord sides in the other order.
	/// </summary>
	[TestFixture]
	public class RecordedInputVariantsTests
	{
		private const string Model = "INPUT_VARIANTS";

		/// <summary>What the variant enters differently from BASE, read from its recorded responses: proves the rig differs where it says.</summary>
		private static readonly Dictionary<string, Func<Recorded, Recorded, bool>> Differs = new()
		{
			["DIRECTION_VECTOR"] = (b, v) => v.Members.All(m => (string)m!["position"]!["definedBy"]! == "directionVector")
				&& b.Members.All(m => (string)m!["position"]!["definedBy"]! == "rotationsOfX"),
			["LCS"] = (b, v) => v.Members.All(m => (string)m!["position"]!["definedBy"]! == "lcs"),
			["BRACES_BY_END"] = (b, v) => Ended(b).Zip(Ended(v)).All(p => (string)p.First!["connectedBy"]! != (string)p.Second!["connectedBy"]!),
			["CHORD_REVERSED"] = (b, v) => Axis(Chord(b), "axisX").Zip(Axis(Chord(v), "axisX")).All(p => Math.Abs(p.First + p.Second) < 1e-9),
			["ROLL_90"] = (b, v) => Rolled(b, v, 90),
			["ROLL_37"] = (b, v) => Rolled(b, v, 37),
			["MIRROR_Y"] = (b, v) => v.Members.All(m => (bool)m!["mirrorY"]!) && b.Members.All(m => !(bool)m!["mirrorY"]!),
			["MIRROR_Z"] = (b, v) => v.Members.All(m => (bool)m!["mirrorZ"]!) && b.Members.All(m => !(bool)m!["mirrorZ"]!),
			["BEARING_ON_CHORD"] = (b, v) => (bool)Chord(v)["isBearing"]! && !(bool)Chord(b)["isBearing"]!,
			["LOADS_IN_PERCENTAGE"] = (b, v) => (bool)v.Settings["loadsInPercentage"]! && !(bool)b.Settings["loadsInPercentage"]!,
			["EQUILIBRIUM_OFF"] = (b, v) => !(bool)v.Settings["loadsInEquilibrium"]! && (bool)b.Settings["loadsInEquilibrium"]!,
			["INACTIVE_EXTRA"] = (b, v) => v.LoadEffects.Count == b.LoadEffects.Count + 1 && v.LoadEffects.Count(le => !(bool)le!["active"]!) == 1,
		};

		private static IEnumerable<string> Variants() => Differs.Keys;

		[TestCaseSource(nameof(Variants))]
		public async Task TheSameJointEnteredAnotherWayGivesTheSameChecks(string variant)
		{
			using var model = await RecordedModel.OpenAsync(Model);
			int baseId = model.Connections.Single(c => c.Name == "BASE").Id;
			int variantId = model.Connections.Single(c => c.Name == variant).Id;
			Assert.That(Differs[variant](Raw(baseId), Raw(variantId)), Is.True, $"rig: {variant} is entered differently from BASE");

			var b = await model.ReadJointAsync(baseId);
			var v = await model.ReadJointAsync(variantId);
			var (vb, rb) = Run(b);
			var (vv, rv) = Run(v);

			Assert.Multiple(() =>
			{
				Assert.That(model.Server.Misses, Is.Empty, "rig: the app made a call the recording does not hold");
				Assert.That(vb.Status, Is.Not.EqualTo("ERROR"), "rig: BASE is assessed");
				Assert.That(vv.Status, Is.EqualTo(vb.Status), variant);
				Assert.That(vv.Errors.Concat(vv.Warnings).Select(g => g.ToString()),
					Is.EqualTo(vb.Errors.Concat(vb.Warnings).Select(g => g.ToString())), variant);
			});
			int numbers = JsonSame.Assert(Comparable(rb, variant), Comparable(rv, variant), variant, absolute: 1e-6);
			Assert.That(numbers, Is.GreaterThan(500), "rig: the comparison is not vacuous");
		}

		/// <summary>The results; for CHORD_REVERSED with the sense of the plane normal taken out (see the summary).</summary>
		private static JsonNode Comparable(List<NorsokFormulaResult> results, string variant)
		{
			var node = JsonSame.Node(results);
			if (variant != "CHORD_REVERSED")
				return node;
			foreach (var detail in node.AsArray().Select(r => r!["JointDetail"]).OfType<JsonObject>())
			{
				foreach (var part in new[] { "Inputs", "Classification" }.Select(k => detail[k]).OfType<JsonObject>())
					foreach (var key in new[] { "MipSd", "MopSd" })
						if (part[key] is JsonValue x && x.TryGetValue(out double d))
							part[key] = Math.Abs(d);
				(detail["ChordStress"] as JsonObject)?.Remove("Sides");
			}
			return node;
		}

		private static (TopologyVerdict Verdict, List<NorsokFormulaResult> Results) Run(RecordedJoint joint)
		{
			TopologyVerdict? verdict = null;
			var results = new List<NorsokFormulaResult>();
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(joint.Members, joint.ActiveLoadEffects, results, 0.0, t => verdict = t.Verdict);
			return (verdict!, results);
		}

		private sealed record Recorded(JsonArray Members, JsonNode Settings, JsonArray LoadEffects);

		private static Recorded Raw(int connectionId)
		{
			JsonNode Read(string file) => JsonNode.Parse(File.ReadAllText(Path.Combine(
				TestContext.CurrentContext.TestDirectory, "TestData", "recorded", Model, $"connections_{connectionId}_{file}.json")))!;
			return new Recorded(Read("members").AsArray(), Read("load-effects_get-load-settings"),
				Read("load-effects__isPercentage=false").AsArray());
		}

		private static JsonNode Chord(Recorded r) => r.Members.Single(m => (bool)m!["isContinuous"]!)!;

		private static IEnumerable<JsonNode?> Ended(Recorded r) => r.Members.Where(m => !(bool)m!["isContinuous"]!);

		private static IEnumerable<double> Axis(JsonNode m, string axis) =>
			new[] { "x", "y", "z" }.Select(k => (double)m["position"]![axis]![k]!);

		private static bool Rolled(Recorded b, Recorded v, double degrees) =>
			b.Members.Zip(v.Members).All(p =>
				Math.Abs((double)p.Second!["position"]!["alphaRotation"]! - (double)p.First!["position"]!["alphaRotation"]! - degrees * Math.PI / 180) < 1e-9);
	}
}
