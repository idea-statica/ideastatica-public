using System.Text.RegularExpressions;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The topology's Notes level in the report: under their own heading after the assumption cards,
	/// never counted as the assumptions the warnings are, with the vocabulary one meaning per word
	/// (assumption = warning sign, note = info sign).
	/// </summary>
	[TestFixture]
	public class ReportNotesTests
	{
		private const string SmallGap = "K gap g = 30.0 mm &lt; 50 mm";
		private const string Info = "&#x24D8;";
		private const string Warn = "&#x26A0;";

		// A, B on one face with the gap given; a thin chord (gamma = 62.5) is what warns.
		internal static (JointTopology Topo, List<NorsokFormulaResult> Results) Joint(
			double gapMm, bool withWarning, double bGapMm = 0.0)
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
			return (topo!, results);
		}

		private static string Page(double gapMm, bool withWarning)
		{
			var (topo, results) = Joint(gapMm, withWarning);
			return NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo });
		}

		private static string NotesBlock(string html)
		{
			int a = html.IndexOf("<div class='topo-notes'>", StringComparison.Ordinal);
			int b = html.IndexOf("</div>", a, StringComparison.Ordinal);
			return html.Substring(a, b - a);
		}

		[Test]
		public void ANoteIsPrintedUnderItsOwnHeading()
		{
			string html = Page(30.0, withWarning: false);
			int heading = html.IndexOf("<div class='topo-notes'>", StringComparison.Ordinal);

			Assert.Multiple(() =>
			{
				Assert.That(heading, Is.GreaterThan(0), "no Notes block");
				Assert.That(html.IndexOf(SmallGap, StringComparison.Ordinal), Is.GreaterThan(heading),
					"the gap note is not under the Notes heading");
				Assert.That(Regex.Matches(html, "class='deriv-h'>" + Info + " Notes ").Count, Is.EqualTo(1));
			});
		}

		[Test]
		public void NoNoteMeansNoNotesBlock()
		{
			Assert.That(Page(60.0, withWarning: false), Does.Not.Contain("topo-notes'"));
		}

		[Test]
		public void TheNotesComeAfterTheAssumptionCard()
		{
			string html = Page(30.0, withWarning: true);
			int card = html.IndexOf("class='card-title'>Assumption", StringComparison.Ordinal);
			int notes = html.IndexOf("<div class='topo-notes'>", StringComparison.Ordinal);
			int firstCheck = html.IndexOf("class='card-title'>Tubular Joint", StringComparison.Ordinal);

			Assert.Multiple(() =>
			{
				Assert.That(card, Is.GreaterThan(0), "rig: the assumption card");
				Assert.That(notes, Is.GreaterThan(card), "notes before the assumption card");
				Assert.That(notes, Is.LessThan(firstCheck), "notes after the first check card");
			});
		}

		[Test]
		public void TheClauseIsPrintedOnceAndQgIsASubscript()
		{
			var (topo, results) = Joint(30.0, withWarning: false);
			topo.Verdict.Notes.Add(new GateMessage(GateKind.KGapLarge, "A", "B", Value: 0.56, Limit: 0.5));
			string block = NotesBlock(NorsokHtmlReportGenerator.GenerateReport("probe.ideaCon",
				new List<(string, List<NorsokFormulaResult>)> { ("CON1", results) },
				topologies: new Dictionary<string, JointTopology> { ["CON1"] = topo }));
			var items = Regex.Matches(block, "<li>(.*?)</li>").Select(m => m.Groups[1].Value).ToList();

			Assert.Multiple(() =>
			{
				Assert.That(items, Has.Count.EqualTo(2));
				foreach (var li in items)
					Assert.That(Regex.Matches(li, @"6\.4\.1").Count, Is.EqualTo(1), li);
				Assert.That(block, Does.Not.Contain("note-ref"));
				Assert.That(items[1], Does.Contain("Q<sub>g</sub>").And.Not.Contain("Q_g"));
				Assert.That(items[1], Does.Contain("A-B: "), "member names stay as they are");
			});
		}

		[Test]
		public void ANoteIsNotCountedAsAnAssumptionAndTheTileSaysAssumptions()
		{
			string html = Page(30.0, withWarning: true);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain(SmallGap), "rig: the note is there");
				Assert.That(html, Does.Contain("outside 10"), "rig: the warning is there");
				Assert.That(Regex.Matches(html, "class='card-title'>Assumption").Count, Is.EqualTo(1),
					"a note became an assumption card");
				Assert.That(Regex.Match(html, @"stat-value'>(\d+)</span><span class='stat-label'>Assumptions<").Groups[1].Value,
					Is.EqualTo("1"), "the tile counts the one assumption, not the topology notes");
				Assert.That(html, Does.Not.Contain("stat-label'>Notes<"));
				Assert.That(html, Does.Contain("1 assumption<"), "the chapter badge");
			});
		}

		[Test]
		public void AJointWithOnlyANoteHasNoAssumptionsTile()
		{
			Assert.That(Page(30.0, withWarning: false), Does.Not.Match("stat-label'>(Assumptions|Notes)<"));
		}

		[Test]
		public void TheAssumptionCardUsesTheWarningSignAndTheInfoSignIsOnlyTheNotes()
		{
			string html = Page(30.0, withWarning: true);
			int a = html.IndexOf("class='card-title'>Assumption", StringComparison.Ordinal);
			int cardStart = html.LastIndexOf("<details", a, StringComparison.Ordinal);
			string card = html.Substring(cardStart, html.IndexOf("</details>", a, StringComparison.Ordinal) - cardStart);
			string withoutNotes = html.Replace(NotesBlock(html), "");

			Assert.Multiple(() =>
			{
				Assert.That(card, Does.Contain("class='status-icon'>" + Warn));
				Assert.That(card, Does.Contain(Warn + " ASSUMPTION").And.Not.Contain("NOTE"));
				Assert.That(card, Does.Not.Contain(Info));
				Assert.That(withoutNotes, Does.Not.Contain(Info), "the info sign belongs to the notes only");
			});
		}
	}
}
