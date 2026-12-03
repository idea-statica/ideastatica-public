using NorsokChecker.Models;
using NorsokChecker.Services;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// f_y of the chord and of a brace come from their own sections. A material that was not found
	/// is reported for that member, never replaced by a default or by the other member's value.
	/// </summary>
	[TestFixture]
	public class JointCheckMaterialTests
	{
		private const string NotFound = "material 'S 460' is not among the steel materials of the project";

		private static JointTopology Topology(double? chordFy, double? braceFy)
		{
			var chordSection = new JointSectionInfo
			{
				Name = "chord", IsCHS = true, D = 141.0, T = 6.5, Fy = chordFy,
				MaterialNote = chordFy == null ? NotFound : null,
			};
			var braceSection = new JointSectionInfo
			{
				Name = "brace", IsCHS = true, D = 76.0, T = 3.5, Fy = braceFy,
				MaterialNote = braceFy == null ? NotFound : null,
			};
			return new JointTopology
			{
				Chord = new JointMemberData { Name = "M1", Section = chordSection, IsContinuous = true },
				BracesMeta = { new BraceMeta { Name = "M2", Section = braceSection, ThetaDeg = 45 } },
				BraceForces = { new PerLoadEffect<BraceForceRow> { Id = 1, Name = "LE1", Rows = { new BraceForceRow { Name = "M2", NSd = 10000 } } } },
				ChordStresses = { new PerLoadEffect<ChordStressRow> { Id = 1, Name = "LE1", Rows = { new ChordStressRow { Name = "M2" } } } },
				Classification = { new PerLoadEffect<KyxClass> { Id = 1, Name = "LE1", Rows = { new KyxClass { Name = "M2", NSd = 10000, FrY = 1.0 } } } },
			};
		}

		private static JointCheckRow Row(JointTopology t) => JointCheckOrchestrator.RunAll(t).Single().Rows.Single();

		[Test]
		public void BothMaterialsKnown_TheBraceIsCheckedWithItsOwnFy()
		{
			var row = Row(Topology(355e6, 460e6));

			Assert.Multiple(() =>
			{
				Assert.That(row.Skipped, Is.False, row.Reason);
				Assert.That(row.Inputs!.FyBrace, Is.EqualTo(460e6), "the brace's own f_y");
				Assert.That(row.Inputs.FyChord, Is.EqualTo(355e6));
			});
		}

		[Test]
		public void ABraceWithoutFy_IsReportedAndNotGivenTheChordsFy()
		{
			var row = Row(Topology(355e6, null));

			Assert.Multiple(() =>
			{
				Assert.That(row.Skipped, Is.True, "the chord's f_y must not stand in for the brace's");
				Assert.That(row.Reason, Does.Contain("M2").And.Contain("S 460").And.Contain("not among the steel materials"));
			});
		}

		[Test]
		public void AChordWithoutFy_IsReportedForTheChord()
		{
			var row = Row(Topology(null, 355e6));

			Assert.Multiple(() =>
			{
				Assert.That(row.Skipped, Is.True);
				Assert.That(row.Reason, Does.Contain("M1").And.Contain("S 460"));
			});
		}

		[Test]
		public void AMemberWhoseMaterialIsNotKnown_ShowsNoFy_NotA355Default()
		{
			var m = new MemberDisplayInfo();
			m.ApplyDisplay(new DisplaySettings(), System.Globalization.CultureInfo.InvariantCulture);

			Assert.Multiple(() =>
			{
				Assert.That(m.Fy, Is.EqualTo(0.0));
				Assert.That(m.FyText, Is.Empty);
				Assert.That(new MemberInfo().Fy, Is.EqualTo(0.0));
			});
		}
	}
}
