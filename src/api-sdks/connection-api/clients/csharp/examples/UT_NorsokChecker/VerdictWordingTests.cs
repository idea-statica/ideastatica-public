using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The verdict names the clause that was checked, not a blanket compliance claim: the report
	/// headline reads "NORSOK N-004 §6.4: PASS" and the per-connection status "§6.4 OK".
	/// </summary>
	[TestFixture]
	public class VerdictWordingTests
	{
		private static List<NorsokFormulaResult> Results(double forceN)
		{
			var members = new List<JointMemberData>
			{
				SyntheticJoint.Chord(500, 10),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 150, originX: -0.1),
				SyntheticJoint.Brace(3, "B", 90.0, 0.0, 150, originX: 0.1),
			};
			var loads = new List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect>
			{
				SyntheticJoint.Load(1, (2, forceN), (3, -forceN)),
			};
			var results = new List<NorsokFormulaResult>();
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(members, loads, results, 0.0, _ => { });
			return results;
		}

		private static string Report(List<NorsokFormulaResult> results) =>
			NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) });

		[Test]
		public void APassingJointIsHeadedWithTheClauseAndPass()
		{
			var results = Results(100e3);
			var verdict = CheckWorkflow.Roll(results);

			Assert.Multiple(() =>
			{
				Assert.That(verdict.Pass, Is.EqualTo("PASS"), "rig: a passing joint");
				Assert.That(verdict.Status, Is.EqualTo("§6.4 OK"));
				Assert.That(Report(results), Does.Contain("NORSOK N-004 &sect;6.4: <strong>PASS</strong>"));
			});
		}

		[Test]
		public void AFailingJointIsHeadedWithTheClauseAndFail()
		{
			var results = Results(1e9);
			var verdict = CheckWorkflow.Roll(results);

			Assert.Multiple(() =>
			{
				Assert.That(verdict.Pass, Is.EqualTo("FAIL"), "rig: a failing joint");
				Assert.That(verdict.Status, Is.EqualTo("§6.4 FAIL"));
				Assert.That(Report(results), Does.Contain("NORSOK N-004 &sect;6.4: <strong>FAIL</strong>"));
			});
		}

		[Test]
		public void NothingCheckedIsHeadedWithTheClauseAndNotAssessed()
		{
			Assert.That(Report(new List<NorsokFormulaResult>()),
				Does.Contain("NORSOK N-004 &sect;6.4: <strong>NOT ASSESSED"));
		}

		[Test]
		public void NoTextClaimsComplianceWithTheWholeStandard()
		{
			Assert.Multiple(() =>
			{
				foreach (var html in new[] { Report(Results(100e3)), Report(Results(1e9)), Report(new List<NorsokFormulaResult>()) })
				{
					Assert.That(html, Does.Not.Contain("COMPLIANT"));
					Assert.That(html, Does.Not.Contain("NORSOK N-004: "));
				}
			});
		}
	}
}
