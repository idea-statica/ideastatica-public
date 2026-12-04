using System.Text.RegularExpressions;
using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// A brace's check row built the way the orchestrator builds it — the classifier's rows and joint
	/// allocation of one load effect — for the derivation page.
	/// </summary>
	internal static class AllocationFixture
	{
		internal sealed record Brace(string Name, int Side, double NSd, double ThetaDeg);

		/// <summary>Five braces on both faces of a chord: K on each face, one tension X pool, Y on M3.</summary>
		internal static readonly Brace[] Reference =
		{
			new("M1", +1, -38213.8090911191, 60),
			new("M3", +1, 160846.71863073632, 40),
			new("M4", -1, -14490.662252002348, 55),
			new("M5", -1, 14563.273053666337, 60),
			new("M6", -1, 20991.010179996443, 90),
		};

		internal static JointCheckRow RowFor(string name, IReadOnlyList<Brace> joint, double gate = 0.0)
		{
			var geom = joint.Select(b => new KyxClassifier.BraceGeom(b.Name, b.Side, b.ThetaDeg, b.NSd)).ToList();
			var (classes, allocation) = KyxClassifier.Allocate(geom, Array.Empty<BraceGap>(), gate);
			var cl = classes.Single(c => c.Name == name);
			var brace = joint.Single(b => b.Name == name);

			var inp = Joint64Input.FromSI(
				D: 0.3, T: 0.012, fyChord: 355e6, d: 0.1, t: 0.006, fyBrace: 355e6,
				thetaDeg: brace.ThetaDeg, g: 0.05,
				frK: cl.FrK, frY: cl.FrY, frX: cl.FrX,
				kComponents: cl.KComponents.Count > 0 ? cl.KComponents.Select(k => (k.Frac, k.GapM ?? 0.0)).ToList() : null,
				nSd: brace.NSd, gammaM: 1.15);
			var res = Norsok64Engine.CheckJoint(inp);
			return new JointCheckRow
			{
				Name = name, Skipped = false, Engine = res, Inputs = inp,
				Classification = cl, Allocation = allocation,
				Util = res.UtilWeighted, Passed = res.Passed,
				NRdWeighted = res.NRdWeighted, MRdIp = res.MRdIp, MRdOp = res.MRdOp,
				WithinRange = res.WithinRange, ChordOverstressed = res.ChordOverstressed,
			};
		}

		internal static string Page(string name, IReadOnlyList<Brace> joint, DisplaySettings? s = null, double gate = 0.0) =>
			NorsokHtmlReportGenerator.GenerateDerivationPage(RowFor(name, joint, gate), name, "CON1", "LE12", "1", "PASS",
				s ?? new DisplaySettings());
	}

	/// <summary>
	/// Each brace's derivation page carries the whole joint's K/Y/X allocation in the state it shows,
	/// then only this brace's substitutions.
	/// </summary>
	[TestFixture]
	public class KyxAllocationBlockTests
	{
		private static string Page(string name, params AllocationFixture.Brace[] extra) =>
			AllocationFixture.Page(name, AllocationFixture.Reference.Concat(extra).ToList());

		private static int Count(string html, string pattern) => Regex.Matches(html, pattern).Count;

		private static string Block(string html)
		{
			int from = html.IndexOf("K / Y / X allocation", StringComparison.Ordinal);
			int to = html.IndexOf("Basic assumptions", StringComparison.Ordinal);
			Assert.That(from, Is.GreaterThanOrEqualTo(0), "the allocation block is missing");
			Assert.That(to, Is.GreaterThan(from), "the block must come before 'Basic assumptions'");
			return html.Substring(from, to - from);
		}

		[Test]
		public void TheBlockIsTitledAndComesImmediatelyBeforeBasicAssumptions()
		{
			string html = Page("M3");
			string block = Block(html);

			Assert.Multiple(() =>
			{
				Assert.That(html, Does.Contain("<p class='deriv-h'>K / Y / X allocation &mdash; whole joint in this state (&sect;6.4.2)</p>"));
				Assert.That(html, Does.Not.Contain("MOCKUP"));
				Assert.That(block, Does.Not.Contain("dashed"));
				Assert.That(block, Does.Not.Contain("Mode "), "nothing of the block belongs near the Mode headings");
				Assert.That(Count(html, "K / Y / X allocation"), Is.EqualTo(1));
			});
		}

		[Test]
		public void TheTableListsEveryBraceOfTheJointOnItsFace()
		{
			string block = Block(Page("M3"));
			var rows = Regex.Matches(block, "<tr[^>]*><td>([^<]*)</td><td><b>(M\\d)</b></td>")
				.Select(m => (Face: m.Groups[1].Value, Name: m.Groups[2].Value)).ToList();

			Assert.That(rows, Is.EqualTo(new[]
			{
				("+ey face", "M1"), ("+ey face", "M3"),
				("&minus;ey face", "M4"), ("&minus;ey face", "M5"), ("&minus;ey face", "M6"),
			}));
		}

		[Test]
		public void OnlyThisBracesRowIsHighlighted()
		{
			foreach (string me in new[] { "M3", "M1" })
			{
				string block = Block(Page(me));
				var lit = Regex.Matches(block, "<tr class='active-class'><td>[^<]*</td><td><b>(M\\d)</b>")
					.Select(m => m.Groups[1].Value).ToList();
				Assert.That(lit, Is.EqualTo(new[] { me }), "highlighted row on " + me + "'s page");
			}
		}

		[Test]
		public void TheSharesColumnIsKThenYThenXAndTheComputingColumnsKeepComputingOrder()
		{
			string block = Block(Page("M3"));

			Assert.Multiple(() =>
			{
				Assert.That(block, Does.Contain("<th>K/Y/X [%]</th>"));
				Assert.That(block, Does.Match(
					"<th>face</th><th>brace</th><th>N<sub>Sd</sub> \\[kN\\]</th><th>&theta;</th><th>\\|q\\| \\[kN\\]</th>"
					+ "<th>T/C</th><th>K \\[kN\\]</th><th>left \\[kN\\]</th><th>X \\[kN\\]</th><th>Y \\[kN\\]</th>"));
				// M3: K 33.094, Y 48.563, X 21.733 of |q| 103.390
				Assert.That(block, Does.Match("<b>M3</b></td>.*?<td>32.0 / 47.0 / 21.0</td>"));
				Assert.That(block, Does.Match("<b>M1</b></td>.*?<td>100.0 / 0.0 / 0.0</td>"));
			});
		}

		[Test]
		public void TheRowsCarryTheClassifiersNumbersInKilonewtons()
		{
			string block = Block(Page("M3"));

			Assert.That(block, Does.Match(
				"<b>M3</b></td><td>160.847</td><td>40.0&deg;</td><td>103.390</td><td>T</td>"
				+ "<td>33.094</td><td>70.296</td><td>21.733</td><td>48.563</td>"));
		}

		[Test]
		public void EachFaceHasASummaryRowAndTheXPoolAndTheCheckFollow()
		{
			string block = Block(Page("M3"));

			Assert.Multiple(() =>
			{
				Assert.That(block, Does.Contain("+ey face: &Sigma;<sub>T</sub> 103.390 &middot; &Sigma;<sub>C</sub> 33.094"));
				Assert.That(block, Does.Contain("K<sub>bal</sub> = min = <b>33.094</b>"));
				Assert.That(block, Does.Contain("&minus;ey face: &Sigma;<sub>T</sub> 33.603 &middot; &Sigma;<sub>C</sub> 11.870"));
				Assert.That(block, Does.Contain("K<sub>bal</sub> = min = <b>11.870</b>"));
				Assert.That(block, Does.Contain("X (tension): +ey face 70.296 against &minus;ey face 21.733"));
				Assert.That(block, Does.Contain("X<sub>bal</sub> = min = <b>21.733</b>"));
				Assert.That(Count(block, "X \\((tension|compression)\\)"), Is.EqualTo(1), "one X pool exists");
				Assert.That(block, Does.Contain("check: net Y = 48.563 = net &Sigma;q = 48.563 &#10003;"));
			});
		}

		[Test]
		public void TheJointRowsComeBeforeTheBracesSubstitutions()
		{
			string block = Block(Page("M3"));

			Assert.That(block.IndexOf("net &Sigma;q", StringComparison.Ordinal),
				Is.LessThan(block.IndexOf("deriv-step-label", StringComparison.Ordinal)));
		}

		[Test]
		public void M3GetsOneKLineOneXLineAndOneYLine()
		{
			string block = Block(Page("M3"));

			Assert.Multiple(() =>
			{
				Assert.That(Count(block, "deriv-step-label'>K pair"), Is.EqualTo(1));
				Assert.That(Count(block, "deriv-step-label'>X share"), Is.EqualTo(1));
				Assert.That(Count(block, "deriv-step-label'>Y share"), Is.EqualTo(1));
				Assert.That(block, Does.Contain(@"33.094\cdot\left(\dfrac{103.390}{103.390}\right)\cdot\left(\dfrac{33.094}{33.094}\right)"));
				Assert.That(block, Does.Contain(@"21.733\cdot\dfrac{70.296}{70.296}"));
				Assert.That(block, Does.Contain(@"70.296 - 21.733"));
				Assert.That(block, Does.Contain(@"48.563\,\mathrm{kN}"));
			});
		}

		[Test]
		public void M1GetsOneKLineAndNoXOrYLine()
		{
			string block = Block(Page("M1"));

			Assert.Multiple(() =>
			{
				Assert.That(Count(block, "deriv-step-label'>K pair"), Is.EqualTo(1));
				Assert.That(Count(block, "deriv-step-label'>X share"), Is.EqualTo(0));
				Assert.That(Count(block, "deriv-step-label'>Y share"), Is.EqualTo(0));
			});
		}

		[Test]
		public void ABraceWithTwoKPartnersGetsTwoKLinesEachNamingItsPartner()
		{
			string block = Block(Page("M4"));
			var labels = Regex.Matches(block, "deriv-step-label'>(K pair.*?)</div>")
				.Select(m => m.Groups[1].Value).ToList();

			Assert.Multiple(() =>
			{
				Assert.That(labels, Has.Count.EqualTo(2));
				Assert.That(string.Concat(labels), Does.Contain("M5").And.Contain("M6"));
				// M5 (tension) is i, M4 (compression) is j; |q_M5| = 14563.27 N * sin 60 deg = 12.612 kN
				Assert.That(block, Does.Contain(@"11.870\cdot\left(\dfrac{12.612}{33.603}\right)\cdot\left(\dfrac{11.870}{11.870}\right)"));
			});
		}

		[Test]
		public void ABraceWithNoTransverseForceGetsOneNoteAndNoSubstitutions()
		{
			string html = Page("M7", new AllocationFixture.Brace("M7", +1, 25000, 0));
			string block = Block(html);

			Assert.Multiple(() =>
			{
				Assert.That(block, Does.Contain("<b>M7</b> has no transverse force"));
				Assert.That(Count(block, "deriv-step-label"), Is.EqualTo(0));
				Assert.That(Count(block, "<tr class='active-class'>"), Is.EqualTo(1), "its row still shows in the table");
			});
		}

		[Test]
		public void TheForcesFollowTheForceUnit()
		{
			string html = AllocationFixture.Page("M3", AllocationFixture.Reference,
				new DisplaySettings { Force = ForceUnit.Newton });
			string block = Block(html);

			Assert.Multiple(() =>
			{
				Assert.That(block, Does.Contain("[N]</th>"));
				Assert.That(block, Does.Contain(@"\mathrm{N}"));
				Assert.That(block, Does.Match(@"<td>10339\d(\.\d+)?</td>"));
			});
		}

		[Test]
		public void AGateForcedBraceSaysSoInOneNoteAndKeepsTheClassifiersNumbers()
		{
			// A +100 kN and B -90 kN at 90 deg on one face; A's left-over of 10 kN is within a 15 % gate.
			var joint = new[]
			{
				new AllocationFixture.Brace("A", +1, 100e3, 90), new AllocationFixture.Brace("B", +1, -90e3, 90),
			};
			string block = Block(AllocationFixture.Page("A", joint, gate: 0.15));

			Assert.Multiple(() =>
			{
				Assert.That(Count(block, "<p class='deriv-note'><b>A</b>: K gate"), Is.EqualTo(1));
				Assert.That(block, Does.Contain("differ because the K gate"), "the check row says why net Y is off");
				Assert.That(block, Does.Contain("<td>T</td><td>100.000</td><td>0.000</td><td>0.000</td><td>0.000</td>"),
					"A: K = |q|, nothing left");
				Assert.That(Count(block, "deriv-step-label'>X share"), Is.EqualTo(0));
				Assert.That(Count(block, "deriv-step-label'>Y share"), Is.EqualTo(0));
			});
		}

		[Test]
		public void APageWithoutAnAllocationHasNoBlock()
		{
			var row = AllocationFixture.RowFor("M3", AllocationFixture.Reference);
			row.Allocation = null;
			string html = NorsokHtmlReportGenerator.GenerateDerivationPage(row, "M3", "CON1", "LE12", "1", "PASS", new DisplaySettings());

			Assert.That(html, Does.Not.Contain("K / Y / X allocation"));
		}
	}
}
