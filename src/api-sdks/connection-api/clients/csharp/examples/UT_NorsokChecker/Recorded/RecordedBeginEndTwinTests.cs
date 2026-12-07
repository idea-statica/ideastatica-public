using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IdeaStatiCa.Api.Connection.Model;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// A brace connected by its End is the same brace as one connected by its Begin when it occupies the
	/// same place and carries the same action on the node. Each *_END model is its Begin model rebuilt by
	/// Recorded/make_end_variant.py: every ended brace switched to connectedBy End with axisX reversed,
	/// its eccentricity and its loads re-expressed in the new local frame. The checks must not change.
	/// </summary>
	[TestFixture]
	public class RecordedBeginEndTwinTests
	{
		private static readonly JsonSerializerOptions Json = new()
		{
			NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
			Converters = { new JsonStringEnumConverter() },
		};

		[TestCase(RecordedModel.K, "K_CONNECTION_END")]
		[TestCase(RecordedModel.X, "X_CONNECTION_END")]
		[TestCase(RecordedModel.TY, "TY_CONNECTION_END")]
		public async Task ABraceConnectedByItsEnd_InTheSamePlaceWithTheSameLoad_GivesTheSameChecks(string beginModel, string endModel)
		{
			using var begin = await RecordedModel.OpenAsync(beginModel);
			using var end = await RecordedModel.OpenAsync(endModel);
			Assert.That(end.Connections.Select(c => (c.Id, c.Name)), Is.EqualTo(begin.Connections.Select(c => (c.Id, c.Name))));

			int braces = 0, numbers = 0, moments = 0;
			var beginResults = new List<(string, List<NorsokFormulaResult>)>();
			var endResults = new List<(string, List<NorsokFormulaResult>)>();
			var beginTopos = new Dictionary<string, JointTopology>();
			var endTopos = new Dictionary<string, JointTopology>();
			foreach (var con in begin.Connections)
			{
				var jb = await begin.ReadJointAsync(con.Id);
				var je = await end.ReadJointAsync(con.Id);

				foreach (var mb in jb.Members.Where(m => !m.IsContinuous))
				{
					var me = je.Members.Single(m => m.Id == mb.Id);
					Assert.Multiple(() =>
					{
						Assert.That((mb.ConnectedBy, me.ConnectedBy), Is.EqualTo((ConMemberConnectedByEnum.Begin, ConMemberConnectedByEnum.End)),
							$"rig {con.Name} {mb.Name}: Begin in the source, End in the twin");
						Assert.That((me.AxisX + mb.AxisX).Norm, Is.LessThan(1e-9), $"rig {con.Name} {mb.Name}: axisX reversed");
						Assert.That((me.Origin - mb.Origin).Norm, Is.LessThan(1e-9), $"rig {con.Name} {mb.Name}: same origin");
					});
					braces++;
				}

				var tb = jb.BuildTopology();
				var te = je.BuildTopology();
				moments += tb.JointChecks.SelectMany(le => le.Rows).Count(r => r.Inputs != null && Math.Abs(r.Inputs.MipSd) > 1 && Math.Abs(r.Inputs.MopSd) > 1);
				numbers += AssertSame(Comparable(tb), Comparable(te), con.Name);

				var rb = new List<NorsokFormulaResult>();
				var re = new List<NorsokFormulaResult>();
				new NorsokCheckRunner(null!, Guid.Empty, _ => { })
					.EvaluateJointChecksFromTopology(jb.Members, jb.ActiveLoadEffects, rb, 0.0, t => beginTopos[con.Name] = t);
				new NorsokCheckRunner(null!, Guid.Empty, _ => { })
					.EvaluateJointChecksFromTopology(je.Members, je.ActiveLoadEffects, re, 0.0, t => endTopos[con.Name] = t);
				Assert.That(rb, Is.Not.Empty, $"rig {con.Name}: the checks ran");
				numbers += AssertSame(JsonSerializer.SerializeToNode(rb, Json)!, JsonSerializer.SerializeToNode(re, Json)!, con.Name + " results");
				beginResults.Add((con.Name, rb));
				endResults.Add((con.Name, re));
			}

			Assert.Multiple(() =>
			{
				Assert.That(braces, Is.GreaterThan(0), "rig: the model has ended braces");
				Assert.That(numbers, Is.GreaterThan(500), "rig: the comparison is not vacuous");
				Assert.That(moments, Is.GreaterThan(0), "rig: some brace carries both in-plane and out-of-plane moment");
			});

			string Report(List<(string, List<NorsokFormulaResult>)> results, Dictionary<string, JointTopology> topos) =>
				NorsokHtmlReportGenerator.GenerateReport("MODEL.ideaCon", results, expandAll: true, topologies: topos,
					loadEffectCounts: (0, 0), display: new DisplaySettings());
			Assert.That(Report(endResults, WithoutLocalEcho(endTopos)), Is.EqualTo(Report(beginResults, WithoutLocalEcho(beginTopos))),
				"the whole report but the table of the loading in the brace's own axes");
		}

		/// <summary>
		/// The topology without what is in the brace's own frame, which differs by construction: the brace
		/// member records and the verbatim echo of its local loading.
		/// </summary>
		private static JsonNode Comparable(JointTopology t)
		{
			var node = JsonSerializer.SerializeToNode(t, Json)!.AsObject();
			node.Remove(nameof(JointTopology.Braces));
			node.Remove(nameof(JointTopology.GapBraces));
			foreach (var row in node[nameof(JointTopology.BraceForces)]!.AsArray().SelectMany(le => le![nameof(PerLoadEffect<BraceForceRow>.Rows)]!.AsArray()))
				foreach (var local in LocalEcho)
					row!.AsObject().Remove(local);
			return node;
		}

		private static readonly string[] LocalEcho =
		{
			nameof(BraceForceRow.LocalN), nameof(BraceForceRow.LocalVy), nameof(BraceForceRow.LocalVz),
			nameof(BraceForceRow.LocalMx), nameof(BraceForceRow.LocalMy), nameof(BraceForceRow.LocalMz),
		};

		private static Dictionary<string, JointTopology> WithoutLocalEcho(Dictionary<string, JointTopology> topos)
		{
			foreach (var row in topos.Values.SelectMany(t => t.BraceForces).SelectMany(le => le.Rows))
				row.LocalN = row.LocalVy = row.LocalVz = row.LocalMx = row.LocalMy = row.LocalMz = 0;
			return topos;
		}

		private static int AssertSame(JsonNode? a, JsonNode? b, string path)
		{
			switch (a)
			{
				case JsonObject oa:
					var ob = b as JsonObject;
					Assert.That(ob?.Select(p => p.Key), Is.EquivalentTo(oa.Select(p => p.Key)), path);
					return oa.Sum(p => AssertSame(p.Value, ob![p.Key], $"{path}.{p.Key}"));
				case JsonArray aa:
					var ab = b as JsonArray;
					Assert.That(ab?.Count, Is.EqualTo(aa.Count), path);
					return aa.Select((x, i) => AssertSame(x, ab![i], $"{path}[{i}]")).Sum();
				case JsonValue va when va.TryGetValue(out double da):
					double db = b!.GetValue<double>();
					if (double.IsFinite(da))
						Assert.That(db, Is.EqualTo(da).Within(1e-9 * Math.Max(1, Math.Abs(da))), path);
					else
						Assert.That(db, Is.EqualTo(da), path);
					return 1;
				default:
					Assert.That(b?.ToJsonString(), Is.EqualTo(a?.ToJsonString()), path);
					return 0;
			}
		}
	}
}
