using System.Text.RegularExpressions;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The topology's Notes level in the report: under their own heading, not counted as the
	/// assumptions (the "Assumption" cards and the Notes tile of the summary) that the warnings are.
	/// </summary>
	[TestFixture]
	public class ReportNotesTests
	{
		private const string SmallGap = "K gap g = 30.0 mm &lt; 50 mm";

		// A, B on one face with the gap given; a thin chord (gamma = 62.5) is what warns.
		private static string Page(double gapMm, bool withWarning)
		{
			double s = (gapMm + 150.0) / 2000.0;
			var members = new List<JointMemberData>
			{
				SyntheticJoint.Chord(500, withWarning ? 4 : 10),
				SyntheticJoint.Brace(2, "A", 90.0, 0.0, 150, originX: -s),
				SyntheticJoint.Brace(3, "B", 90.0, 0.0, 150, originX: s),
			};
			var loads = new List<IdeaStatiCa.Api.Connection.Model.ConLoadEffect>
			{
				SyntheticJoint.Load(1, (2, 100e3), (3, -100e3)),
			};
			var results = new List<NorsokFormulaResult>();
			JointTopology? topo = null;
			new NorsokCheckRunner(null!, Guid.Empty, _ => { })
				.EvaluateJointChecksFromTopology(members, loads, results, 0.0, t => topo = t);

			return NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo! });
		}

		[Test]
		public void ANoteIsPrintedUnderItsOwnHeadingWithTheClause()
		{
			string html = Page(30.0, withWarning: false);
			int heading = html.IndexOf("<div class='topo-notes'>", StringComparison.Ordinal);

			Assert.Multiple(() =>
			{
				Assert.That(heading, Is.GreaterThan(0), "no Notes block");
				Assert.That(html.IndexOf(SmallGap, StringComparison.Ordinal), Is.GreaterThan(heading),
					"the gap note is not under the Notes heading");
				Assert.That(html, Does.Contain("<span class='note-ref'>&sect;6.4.1</span>"));
				Assert.That(Regex.Matches(html, "class='deriv-h'>Notes ").Count, Is.EqualTo(1));
			});
		}

		[Test]
		public void NoNoteMeansNoNotesBlock()
		{
			Assert.That(Page(60.0, withWarning: false), Does.Not.Contain("topo-notes'"));
		}

		[Test]
		public void ANoteIsNotCountedAsAnAssumption()
		{
			string html = Page(30.0, withWarning: true);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain(SmallGap), "rig: the note is there");
				Assert.That(html, Does.Contain("outside 10"), "rig: the warning is there");
				Assert.That(Regex.Matches(html, "class='card-title'>Assumption").Count, Is.EqualTo(1),
					"a note became an assumption card");
				Assert.That(Regex.Match(html, @"stat-value'>(\d+)</span><span class='stat-label'>Notes<").Groups[1].Value,
					Is.EqualTo("1"), "the Notes tile counts the one assumption, not the topology note");
			});
		}

		[Test]
		public void AJointWithOnlyANoteHasNoNotesTile()
		{
			Assert.That(Page(30.0, withWarning: false), Does.Not.Match("stat-label'>Notes<"));
		}
	}
}
