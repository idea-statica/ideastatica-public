using System.IO;
using IdeaStatiCa.Api.Connection.Model;
using Newtonsoft.Json.Linq;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// Decision R1: a model whose loads are stored as percentages is read with isPercentage=false and
	/// gives the same absolute loads as the same model stored with absolute loads. PCT_LOADS and
	/// ABS_LOADS are the one model recorded twice (service 26.1.0.5973, whose bug 39465 answers
	/// isPercentage=true with absolute values, so only the request tells the two readings apart).
	/// </summary>
	[TestFixture]
	public class RecordedPercentageLoadsTests
	{
		private static JToken Json(string model, string file) =>
			JToken.Parse(File.ReadAllText(Path.Combine(RecordedApiServer.RecordedDir(model), file)));

		private static List<(int Member, string Position, double N, double Vy, double Vz, double Mx, double My, double Mz)> Loadings(
			ConLoadEffect le) => le.MemberLoadings
			.Select(ml => (ml.MemberId, ml.Position.ToString(), ml.SectionLoad.N, ml.SectionLoad.Vy, ml.SectionLoad.Vz,
				ml.SectionLoad.Mx, ml.SectionLoad.My, ml.SectionLoad.Mz))
			.OrderBy(x => x.MemberId).ThenBy(x => x.Item2).ToList();

		[Test]
		public async Task ARecordedPercentageModel_IsReadWithIsPercentageFalse_AndGivesTheAbsoluteLoadsOfTheAbsoluteModel()
		{
			Assert.Multiple(() =>
			{
				Assert.That((bool)Json(RecordedModel.PctLoads, "connections_1_load-effects_get-load-settings.json")["loadsInPercentage"]!,
					Is.True, "rig: the model stores its loads as percentages");
				Assert.That((bool)Json(RecordedModel.AbsLoads, "connections_1_load-effects_get-load-settings.json")["loadsInPercentage"]!,
					Is.False, "rig: the control stores absolute loads");
			});

			using var pct = await RecordedModel.OpenAsync(RecordedModel.PctLoads);
			using var abs = await RecordedModel.OpenAsync(RecordedModel.AbsLoads);
			var fromPct = await pct.ReadJointAsync(1);
			var fromAbs = await abs.ReadJointAsync(1);

			Assert.Multiple(() =>
			{
				Assert.That(pct.Server.Misses, Is.Empty, "the app made a call the recording does not hold");
				Assert.That(pct.Server.Requests, Has.One.EndsWith("/connections/1/load-effects?isPercentage=false"));
				Assert.That(pct.Server.Requests.Any(r => r.Contains("isPercentage=true")), Is.False);
				Assert.That(fromPct.AllLoadEffects.Select(le => le.IsPercentage), Has.All.False);

				Assert.That(fromPct.AllLoadEffects, Has.Count.EqualTo(fromAbs.AllLoadEffects.Count));
				Assert.That(fromPct.AllLoadEffects, Has.Count.EqualTo(2), "rig: the recorded load effects");
				int values = 0;
				foreach (var (a, b) in fromAbs.AllLoadEffects.Zip(fromPct.AllLoadEffects))
				{
					Assert.That(b.Id, Is.EqualTo(a.Id));
					Assert.That(Loadings(b), Is.EqualTo(Loadings(a)), $"LE{a.Id}: the same absolute loads");
					values += Loadings(a).Count * 6;
				}
				Assert.That(values, Is.GreaterThan(0));
				Assert.That(fromAbs.AllLoadEffects.SelectMany(Loadings).Any(l => Math.Abs(l.My) > 1e3),
					"rig: the loads are real forces in N and N.m, not ratios");
			});
		}
	}
}
