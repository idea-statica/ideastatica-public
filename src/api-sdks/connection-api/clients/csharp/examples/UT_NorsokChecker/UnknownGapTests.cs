using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// A gap computed without one of the diameters it depends on is not evidence of an overlap.
	///
	/// A missing D taken as 0 shortens each foot to nothing and moves the landing point, and the
	/// toe-to-toe subtraction then comes out negative — "feet overlap, out of 6.4 gap rules" for
	/// braces that are physically clear. The joint still cannot be checked (the missing diameter is
	/// the true reason, and the section gates say so), but it is not accused of a geometry it does
	/// not have.
	/// </summary>
	[TestFixture]
	public class UnknownGapTests
	{
		private static BraceGap Gap(double gapM, bool known) => new()
		{
			A = "M4", B = "M5", GapM = gapM, Side = -1, Adjacent = true, Known = known,
		};

		/// <summary>
		/// Runs the REAL gate — JointTopologyBuilder.FinalizeVerdict — not a copy of its filter.
		///
		/// A test that re-implements the `Adjacent &amp;&amp; Known &amp;&amp; GapM &lt; 0` condition tests the copy:
		/// it cannot fail when the production code changes.
		/// </summary>
		private static List<string> Errors(params BraceGap[] gaps)
		{
			var topo = new JointTopology();
			topo.Gaps.AddRange(gaps);
			JointTopologyBuilder.FinalizeVerdict(topo);
			return topo.Verdict.Errors.Texts().ToList();
		}

		[Test]
		public void AnUnknownNegativeGapIsNotReportedAsAnOverlap()
		{
			var errors = Errors(Gap(-0.032, known: false));

			Assert.Multiple(() =>
			{
				Assert.That(errors, Is.Empty, "an unmeasured gap is not evidence of an overlap");
				Assert.That(errors.Any(e => e.Contains("overlap")), Is.False);
			});
		}

		/// <summary>
		/// The known-good positive: a real overlap must still be caught, or this fix would have
		/// silenced the gate it was meant to make honest.
		/// </summary>
		[Test]
		public void AMeasuredOverlapIsStillReported()
		{
			var errors = Errors(Gap(-0.032, known: true));

			Assert.Multiple(() =>
			{
				Assert.That(errors, Has.Count.EqualTo(1));
				Assert.That(errors[0], Does.Contain("feet overlap"));
			});
		}

		[Test]
		public void AMeasuredClearGapIsNotAnOverlap()
		{
			Assert.That(Errors(Gap(0.0015, known: true)), Is.Empty);
		}

		/// <summary>
		/// The verdict as a whole, since that is what the caller acts on: an unknown gap must not
		/// push it to ERROR, because ERROR is what stops §6.4 from being evaluated at all.
		/// </summary>
		[Test]
		public void AnUnknownGapDoesNotMakeTheVerdictAnError()
		{
			var topo = new JointTopology();
			topo.Gaps.Add(Gap(-0.032, known: false));
			JointTopologyBuilder.FinalizeVerdict(topo);

			Assert.That(topo.Verdict.Status, Is.EqualTo("OK"));
		}

		/// <summary>Gaps default to known: the flag marks the exception, not the rule.</summary>
		[Test]
		public void AGapIsKnownUnlessSaidOtherwise()
		{
			Assert.That(new BraceGap().Known, Is.True);
		}
	}
}
