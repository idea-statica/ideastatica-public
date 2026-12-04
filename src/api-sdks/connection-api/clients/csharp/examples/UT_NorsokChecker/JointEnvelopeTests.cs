using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// Pins the per-brace envelope selection rule.
	///
	/// The python reference has no envelope (it returns the per-LE matrix and lets its UI envelope
	/// it), so the rule is pinned here on hand-built rows. A defect could live in it: the rule used to
	/// order by utilisation AND pass/fail at once, which could drop a failing state or report a
	/// governing utilisation far below the real worst.
	/// </summary>
	[TestFixture]
	public class JointEnvelopeTests
	{
		private static PerLoadEffect<JointCheckRow> Le(int id, string name, params JointCheckRow[] rows)
			=> new() { Id = id, Name = name, Rows = rows.ToList() };

		private static JointCheckRow Row(string brace, double util, bool passed)
			=> new() { Name = brace, Util = util, Passed = passed, Skipped = false };

		private static JointCheckRow Skipped(string brace, string reason)
			=> new() { Name = brace, Skipped = true, Reason = reason };

		/// <summary>
		/// The regression this class exists for. A failing state between two passing ones used to
		/// be promoted on its FAIL alone and then overwritten by the next higher-util PASS, so the
		/// envelope reported PASS while a FAIL existed. A failed row now governs over every passing
		/// one, whatever the utilisations.
		/// </summary>
		[Test]
		public void Pick_FailedRowGoverns_EvenWhenAPassingRowHasHigherUtil()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.80, passed: true)),
				Le(2, "LE2", Row("B1", 0.05, passed: false)),
				Le(3, "LE3", Row("B1", 0.60, passed: true)),
			};

			var gov = JointEnvelope.Pick(les, "B1");

			Assert.That(gov, Is.Not.Null);
			Assert.Multiple(() =>
			{
				Assert.That(gov!.Row.Passed, Is.False, "the failed state must govern");
				Assert.That(gov.Row.Util, Is.EqualTo(0.05).Within(1e-12));
				Assert.That(gov.LeId, Is.EqualTo(2), "and the pointer must name the state it came from");
				Assert.That(gov.LeName, Is.EqualTo("LE2"));
			});
		}

		/// <summary>
		/// The same rule on other shapes: the failed state first, last, among several, with two failed ones
		/// (the higher of those governs) and passing rows all around with higher utilisations. "0.9P" is a
		/// pass at 0.9, "0.1F" a fail at 0.1; the load effects are numbered from 1 in the order given.
		/// </summary>
		[TestCase("0.1F,0.9P,0.95P", 1, TestName = "the failed state first")]
		[TestCase("0.9P,0.95P,0.1F", 3, TestName = "the failed state last")]
		[TestCase("0.99P,0.2F,0.7P,0.3F,0.98P", 4, TestName = "two failed states: the higher of them")]
		[TestCase("0.99P,0.3F,0.7P,0.2F,0.98P", 2, TestName = "two failed states, the higher one earlier")]
		public void Pick_FailedRowGoverns_WhereverItSitsAmongPassingRowsOfHigherUtil(string spec, int expectedLe)
		{
			var les = spec.Split(',').Select((s, i) => Le(i + 1, $"LE{i + 1}", Row("B1",
				double.Parse(s[..^1], System.Globalization.CultureInfo.InvariantCulture), passed: s[^1] == 'P'))).ToArray();

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.LeId, Is.EqualTo(expectedLe));
				Assert.That(gov.Row.Passed, Is.False);
				Assert.That(JointEnvelope.Pick(les.Reverse().ToArray(), "B1")!.LeId, Is.EqualTo(expectedLe), "and in the reverse order");
			});
		}

		/// <summary>
		/// A row that fails with a FINITE utilisation, from the engine: a K brace in tension on a chord with
		/// sigma_my = -780 MPa. Q_f(moment) = -0.192 makes M_Rd negative although no moment acts, so the row
		/// is FAIL at N / N_Rd = 100 / 832.54 = 0.120. A passing state of the same brace at 600 / 2206.85 = 0.272
		/// (no chord stress, Q_f = 1) has the higher utilisation and must not govern.
		/// </summary>
		[Test]
		public void Pick_ARowThatFailsAtAFiniteUtil_GovernsOverAPassingRowWithAHigherOne()
		{
			JointCheckRow FromEngine(double nKn, double smy)
			{
				var r = Norsok64Engine.CheckJoint(Joint64Input.FromKn(
					D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
					frK: 1.0, frY: 0.0, frX: 0.0, nSdKn: nKn, sigmaMySdMpa: smy));
				return new JointCheckRow
				{
					Name = "B1", Util = r.UtilWeighted, Passed = r.Passed,
					ChordOverstressed = r.ChordOverstressed, Engine = r,
				};
			}

			var failing = FromEngine(100, -780);
			var passing = FromEngine(600, 0);
			var les = new[] { Le(1, "LE1", passing), Le(2, "LE2", failing) };

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(failing.Util, Is.EqualTo(0.12011).Within(1e-5), "rig: a finite utilisation, by hand");
				Assert.That(passing.Util, Is.EqualTo(0.27189).Within(1e-5), "rig: the passing state is the higher one, by hand");
				Assert.That(passing.Passed, Is.True);
				Assert.That(failing.Passed, Is.False);
				Assert.That(gov.LeId, Is.EqualTo(2));
				Assert.That(gov.Row.ChordOverstressed, Is.True);
				Assert.That(JointEnvelope.Pick(les.Reverse().ToArray(), "B1")!.LeId, Is.EqualTo(2), "in the reverse order too");
			});
		}

		/// <summary>Among passing rows the highest utilisation still governs.</summary>
		[Test]
		public void Pick_AmongPassingRows_HighestUtilGoverns()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.60, passed: true)),
				Le(2, "LE2", Row("B1", 0.80, passed: true)),
				Le(3, "LE3", Row("B1", 0.70, passed: true)),
			};

			Assert.That(JointEnvelope.Pick(les, "B1")!.LeId, Is.EqualTo(2));
		}

		/// <summary>Among failed rows the highest utilisation governs, in any order.</summary>
		[Test]
		public void Pick_AmongFailedRows_HighestUtilGoverns()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 1.10, passed: false)),
				Le(2, "LE2", Row("B1", 0.90, passed: true)),
				Le(3, "LE3", Row("B1", 1.40, passed: false)),
				Le(4, "LE4", Row("B1", 1.20, passed: false)),
			};

			Assert.Multiple(() =>
			{
				Assert.That(JointEnvelope.Pick(les, "B1")!.LeId, Is.EqualTo(3));
				Assert.That(JointEnvelope.Pick(les.Reverse().ToArray(), "B1")!.LeId, Is.EqualTo(3));
			});
		}

		/// <summary>
		/// End to end through the engine: LE1 passes at a finite utilisation, LE2 has a chord with
		/// Q_f(Y) &lt; 0. LE2 has Util = +infinity and FAIL, so it governs and the brace verdict is FAIL.
		/// Q_f values by hand for LE2: Y -0.592 (overstressed), K +0.209, moment +0.159.
		/// </summary>
		[Test]
		public void Pick_ChordOverstressedRow_GovernsOverAPassingRowWithHigherFiniteUtil()
		{
			JointCheckRow FromEngine(double sa, double smy, double smz)
			{
				var r = Norsok64Engine.CheckJoint(Joint64Input.FromKn(
					D: 508, T: 16, fyChord: 355, d: 300, t: 12, fyBrace: 355, thetaDeg: 45, g: 60,
					frK: 0.0, frY: 1.0, frX: 0.0,
					nSdKn: -200, mipSdKnm: 10, mopSdKnm: 5,
					sigmaASdMpa: sa, sigmaMySdMpa: smy, sigmaMzSdMpa: smz));
				return new JointCheckRow
				{
					Name = "B1", Util = r.UtilWeighted, Passed = r.Passed,
					ChordOverstressed = r.ChordOverstressed, Engine = r,
				};
			}

			var passing = FromEngine(0, 0, 0);
			var overstressed = FromEngine(-320, 330, 250);
			var les = new[] { Le(1, "LE1", passing), Le(2, "LE2", overstressed) };

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(passing.Passed, Is.True, "control: LE1 passes");
				Assert.That(double.IsFinite(passing.Util), Is.True);
				Assert.That(gov.LeId, Is.EqualTo(2));
				Assert.That(gov.Row.Passed, Is.False);
				Assert.That(double.IsPositiveInfinity(gov.Row.Util), Is.True);
				Assert.That(gov.RunnerUpLeId, Is.EqualTo(1), "the passing state is the runner-up");
			});
		}

		/// <summary>Order must not change the winner — the same three rows, reversed.</summary>
		[Test]
		public void Pick_IsOrderIndependent()
		{
			var forward = new[]
			{
				Le(1, "LE1", Row("B1", 0.80, passed: true)),
				Le(2, "LE2", Row("B1", 0.05, passed: false)),
				Le(3, "LE3", Row("B1", 0.60, passed: true)),
			};
			var reversed = forward.Reverse().ToArray();

			Assert.That(JointEnvelope.Pick(reversed, "B1")!.LeId,
				Is.EqualTo(JointEnvelope.Pick(forward, "B1")!.LeId));
		}

		/// <summary>
		/// A chord-overstressed / out-of-range row carries +infinity and is failed: it governs.
		/// </summary>
		[Test]
		public void Pick_InfiniteUtilGoverns()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.95, passed: true)),
				Le(2, "LE2", Row("B1", double.PositiveInfinity, passed: false)),
			};

			var gov = JointEnvelope.Pick(les, "B1");

			Assert.That(gov!.LeId, Is.EqualTo(2));
			Assert.That(double.IsPositiveInfinity(gov.Row.Util));
		}

		/// <summary>A skipped row must never win over a real one, whatever the order.</summary>
		[Test]
		public void Pick_SkippedNeverBeatsAReal()
		{
			var les = new[]
			{
				Le(1, "LE1", Skipped("B1", "missing section data")),
				Le(2, "LE2", Row("B1", 0.10, passed: true)),
				Le(3, "LE3", Skipped("B1", "missing section data")),
			};

			var gov = JointEnvelope.Pick(les, "B1");

			Assert.That(gov!.LeId, Is.EqualTo(2));
			Assert.That(gov.Row.Skipped, Is.False);
		}

		/// <summary>
		/// Skipped everywhere → the SKIPPED row is still returned, carrying its reason.
		///
		/// This test used to assert null, which is what the code did — and it pinned a real defect
		/// rather than the reference rule. With null, the caller added no result of any kind: a
		/// three-brace joint where one brace carries no force in any state published two rows,
		/// counted two checks, and the connection read PASS with a brace nobody had assessed,
		/// invisible in the grid, the §6.4 tab and the report alike. The python reference
		/// (ui.html envelopeData) accepts the first row unconditionally for exactly this reason.
		/// </summary>
		[Test]
		public void Pick_ReturnsTheSkippedRowWhenSkippedEverywhere()
		{
			var les = new[]
			{
				Le(1, "LE1", Skipped("B1", "no axial force to classify")),
				Le(2, "LE2", Skipped("B1", "no axial force to classify")),
			};

			var gov = JointEnvelope.Pick(les, "B1");

			Assert.Multiple(() =>
			{
				Assert.That(gov, Is.Not.Null, "a brace must never vanish from the envelope");
				Assert.That(gov!.Row.Skipped, Is.True, "and it must be recognisable as unassessed");
				Assert.That(gov.Row.Reason, Is.EqualTo("no axial force to classify"));
				Assert.That(JointEnvelope.SkipReason(les, "B1"), Is.EqualTo("no axial force to classify"));
			});
		}

		/// <summary>A brace with no row at all in any state is the one case that yields null.</summary>
		[Test]
		public void Pick_ReturnsNullOnlyWhenTheBraceHasNoRowAtAll()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.5, true)),
				Le(2, "LE2", Row("B1", 0.6, true)),
			};

			Assert.That(JointEnvelope.Pick(les, "B2"), Is.Null);
		}

		/// <summary>
		/// The consequence that made the null case a defect rather than a detail: EVERY brace of the
		/// joint must come back from the envelope, so the caller can publish one row each. With the
		/// third brace dropped, the connection counted two checks out of three and read PASS.
		///
		/// Asserted as a count over the brace set, not per brace, because that is the property that
		/// was violated — each individual Pick call looked reasonable in isolation.
		/// </summary>
		[Test]
		public void Pick_YieldsARowForEveryBrace_EvenTheUnassessedOne()
		{
			var braces = new[] { "B1", "B2", "B3" };
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.40, true), Row("B2", 0.70, true),
					Skipped("B3", "no axial force to classify (K/Y/X = 0) and no bending load")),
				Le(2, "LE2", Row("B1", 0.55, true), Row("B2", 0.30, true),
					Skipped("B3", "no axial force to classify (K/Y/X = 0) and no bending load")),
			};

			var governing = braces
				.Select(b => new { Brace = b, Gov = JointEnvelope.Pick(les, b) })
				.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(governing.Count(g => g.Gov != null), Is.EqualTo(3),
					"a three-brace joint must produce three envelope entries, assessed or not");
				Assert.That(governing.Single(g => g.Brace == "B3").Gov!.Row.Skipped, Is.True,
					"and the unassessed one must be marked, not omitted");
				Assert.That(governing.Where(g => g.Brace != "B3").All(g => !g.Gov!.Row.Skipped), Is.True,
					"while the loaded braces keep their real governing rows");
			});
		}

		/// <summary>
		/// Braces are enveloped independently — two braces may be governed by different states.
		/// This is what makes the pointer per-brace rather than per-connection.
		/// </summary>
		[Test]
		public void Pick_BracesGovernIndependently()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.90, true), Row("B2", 0.10, true)),
				Le(2, "LE2", Row("B1", 0.20, true), Row("B2", 0.70, true)),
			};

			Assert.Multiple(() =>
			{
				Assert.That(JointEnvelope.Pick(les, "B1")!.LeId, Is.EqualTo(1));
				Assert.That(JointEnvelope.Pick(les, "B2")!.LeId, Is.EqualTo(2));
			});
		}

		/// <summary>An unnamed load effect falls back to a readable "LE{id}" label.</summary>
		[Test]
		public void Pick_UnnamedLoadEffectGetsAFallbackLabel()
		{
			var les = new[] { Le(7, "", Row("B1", 0.5, true)) };

			Assert.That(JointEnvelope.Pick(les, "B1")!.LeName, Is.EqualTo("LE7"));
		}

		/// <summary>
		/// The runner-up is the SECOND-highest utilisation, so the report can print the margin.
		///
		/// The signal a reviewer wants from an envelope: whether the winner won by a mile or by a
		/// whisker. A 0.3-point gap means a small change to the model hands the joint to a different
		/// state; a 30-point gap means it does not. Unrecoverable from a dump of every state.
		/// </summary>
		[Test]
		public void Pick_ReportsTheSecondHighestUtilisation()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.42, passed: true)),
				Le(9, "LE9", Row("B1", 0.80, passed: true)),
				Le(3, "LE3", Row("B1", 0.71, passed: true)),
			};

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.LeName, Is.EqualTo("LE9"), "control: the highest still governs");
				Assert.That(gov.RunnerUpLeName, Is.EqualTo("LE3"), "the second-highest, not the first LE");
				Assert.That(gov.RunnerUpUtil, Is.EqualTo(0.71).Within(1e-12));
				Assert.That(gov.Absence, Is.EqualTo(JointEnvelope.RunnerUpAbsence.None));
			});
		}

		/// <summary>
		/// An exact tie still reports a runner-up. Filtering the candidates by utilisation instead
		/// of by ID would drop both tied states and report no runner-up on the one joint where the
		/// margin is zero — precisely the case the column exists to surface.
		/// </summary>
		[Test]
		public void Pick_AnExactTieStillHasARunnerUp()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.65, passed: true)),
				Le(2, "LE2", Row("B1", 0.65, passed: true)),
			};

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.RunnerUpUtil, Is.EqualTo(0.65).Within(1e-12), "a zero margin IS the finding");
				Assert.That(gov.RunnerUpLeName, Is.Not.EqualTo(gov.LeName), "and it is the OTHER state");
			});
		}

		/// <summary>
		/// A skipped state is never the runner-up: it never governs, so it cannot come second
		/// either. Reporting it would invite the reader to compare against a check that never ran.
		/// </summary>
		[Test]
		public void Pick_ASkippedStateIsNotTheRunnerUp()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", 0.55, passed: true)),
				Le(2, "LE2", Skipped("B1", "no force on this brace")),
			};

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.RunnerUpUtil, Is.Null);
				Assert.That(gov.Absence, Is.EqualTo(JointEnvelope.RunnerUpAbsence.OthersSkipped),
					"and the report says which of the three reasons applies");
			});
		}

		/// <summary>
		/// A row that could not be checked at all carries +infinity — it wins the envelope on that
		/// alone, which is intended, but it must not be reported as a runner-up utilisation.
		/// </summary>
		[Test]
		public void Pick_AnUncheckableStateIsNotAMeaningfulRunnerUp()
		{
			var les = new[]
			{
				Le(1, "LE1", Row("B1", double.PositiveInfinity, passed: false)),
				Le(2, "LE2", Row("B1", 0.40, passed: true)),
			};

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.LeName, Is.EqualTo("LE1"), "control: infinity governs, as it should");
				Assert.That(gov.RunnerUpUtil, Is.EqualTo(0.40).Within(1e-12),
					"and the real state below it is the runner-up");
			});

			// The other way round: the infinite one must not become a runner-up figure.
			var reversed = JointEnvelope.Pick(new[]
			{
				Le(1, "LE1", Row("B1", 0.40, passed: true)),
				Le(2, "LE2", Row("B1", double.PositiveInfinity, passed: false)),
			}, "B1")!;

			Assert.That(reversed.RunnerUpUtil, Is.Null.Or.Not.EqualTo(double.PositiveInfinity),
				"an unusable utilisation is never printed as a margin");
		}

		/// <summary>
		/// ONE load effect: there is no runner-up, and the reason is not the same as "the others
		/// were skipped". Three different facts print as one dash unless they are distinguished.
		///
		/// This case does NOT occur in the app's test model — eight distinct states appear as
		/// governing there — so it needs its own fixture. A fixture that cannot contain the case a
		/// test claims to cover is a test that cannot fail.
		/// </summary>
		[Test]
		public void Pick_ASingleStateHasNoRunnerUpAndSaysSo()
		{
			var les = new[] { Le(1, "LE1", Row("B1", 0.55, passed: true)) };

			var gov = JointEnvelope.Pick(les, "B1")!;

			Assert.Multiple(() =>
			{
				Assert.That(gov.RunnerUpUtil, Is.Null);
				Assert.That(gov.Absence, Is.EqualTo(JointEnvelope.RunnerUpAbsence.SingleState),
					"'only one state existed' is not 'the others produced nothing'");
			});
		}
	}
}
