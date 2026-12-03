using System.IO;
using NorsokChecker.Services;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The service window: 26.1.0.5973 (the first release, the first build with the cross-section
	/// geometry endpoint) to any later 26.1 patch. Everything else is refused, and so is a version
	/// that cannot be read.
	/// </summary>
	[TestFixture]
	public class ServiceLocatorTests
	{
		[TestCase("26.1.0.5973")]
		[TestCase("26.1.0.5974")]
		[TestCase("26.1.1.2809")]
		[TestCase("26.1.2.3610")]
		[TestCase("26.1.9.1")]
		[TestCase("\"26.1.2.3610\"")]
		public void ASupportedVersion_IsAccepted(string reported)
		{
			Assert.Multiple(() =>
			{
				Assert.That(ServiceLocator.IsSupported(reported), Is.True);
				Assert.That(ServiceLocator.RefusalReason(ServiceLocator.VersionOf(reported)), Is.Null);
			});
		}

		[TestCase("26.0.6.1135", TestName = "26.0 is refused")]
		[TestCase("26.0.0.1", TestName = "an early 26.0 is refused")]
		[TestCase("25.1.5.1504", TestName = "25.1 is refused")]
		[TestCase("26.1.0.5972", TestName = "one build before the first release is refused")]
		[TestCase("26.1.0.2007", TestName = "a 26.1 pre-release is refused")]
		[TestCase("26.1.0.0404", TestName = "an early 26.1 pre-release is refused")]
		[TestCase("26.1", TestName = "26.1 without a build is refused")]
		[TestCase("26.2.0.100", TestName = "26.2 is refused")]
		[TestCase("27.0.0.1", TestName = "27.0 is refused")]
		[TestCase("27.1.2.3", TestName = "27.1 is refused")]
		[TestCase("", TestName = "an empty version is refused")]
		[TestCase(null, TestName = "no version is refused")]
		[TestCase("garbage", TestName = "an unreadable version is refused")]
		public void AnUnsupportedOrUnreadableVersion_IsRefused(string? reported)
		{
			Assert.Multiple(() =>
			{
				Assert.That(ServiceLocator.IsSupported(reported), Is.False);
				Assert.That(ServiceLocator.RefusalReason(ServiceLocator.VersionOf(reported)), Is.Not.Null.And.Not.Empty);
			});
		}

		[Test]
		public void TheFloorIsBuild5973OfTheFirstRelease_OneBuildEarlierIsRefused()
		{
			var below = new Version(26, 1, 0, 5972);
			var floor = new Version(26, 1, 0, 5973);

			Assert.Multiple(() =>
			{
				Assert.That(ServiceLocator.IsUsableVersion(below), Is.False, "26.1.0.5972");
				Assert.That(ServiceLocator.RefusalReason(below), Does.Contain("pre-release"));
				Assert.That(ServiceLocator.IsUsableVersion(floor), Is.True, "26.1.0.5973");
				Assert.That(ServiceLocator.RefusalReason(floor), Is.Null);
				Assert.That(ServiceLocator.IsUsableVersion(new Version(26, 1, 1, 1)), Is.True,
					"a later patch has a lower build number and is still supported");
			});
		}

		[Test]
		public void TheRefusalSaysWhichKindOfVersionItWas()
		{
			string? Why(string v) => ServiceLocator.RefusalReason(ServiceLocator.VersionOf(v));

			Assert.Multiple(() =>
			{
				Assert.That(Why("26.0.6.1135"), Does.Contain("API v5"));
				Assert.That(Why("26.1.0.2007"), Does.Contain("pre-release").And.Contain("geometry"));
				Assert.That(Why("26.2.0.100"), Does.Contain("newer"));
				Assert.That(Why("garbage"), Does.Contain("could not be read"));
			});
		}

		[Test]
		public void TheSupportedVersionsAreNamedInTheMessageText()
		{
			Assert.That(ServiceLocator.SupportedText, Does.Contain("26.1.0.5973").And.Contain("26.1"));
		}

		[TestCase("26.1.0.5973", 26, 1, 0, 5973)]
		[TestCase("26.1.2.3610", 26, 1, 2, 3610)]
		[TestCase("26.1.0.5973+fb10a3dc", 26, 1, 0, 5973)]
		public void TheFullVersionIsRead(string text, int major, int minor, int build, int revision)
		{
			Assert.That(ServiceLocator.VersionOf(text), Is.EqualTo(new Version(major, minor, build, revision)));
		}

		[Test]
		public void TheDefaultInstallFolderIs261()
		{
			Assert.That(ServiceLocator.DefaultInstallDir, Does.EndWith(@"StatiCa 26.1"));
		}

		[Test]
		public void TheFileVersionOfAnExeIsRead_AndAMissingFileIsNull()
		{
			Assert.Multiple(() =>
			{
				Assert.That(ServiceLocator.VersionOfExe(Environment.ProcessPath!)?.Major, Is.GreaterThan(0));
				Assert.That(ServiceLocator.VersionOfExe(Path.Combine(Path.GetTempPath(), "no-such-service.exe")), Is.Null);
			});
		}

		/// <summary>Installs found by folder, newest first, with only the supported ones passing the filter the app applies.</summary>
		[Test]
		public void OnlySupportedInstallsAreOffered_NewestFirst()
		{
			string root = Path.Combine(Path.GetTempPath(), "norsok-locator-" + Guid.NewGuid().ToString("N"));
			try
			{
				foreach (var name in new[]
				{
					"StatiCa 26.0.6.1135", "StatiCa 26.1.0.0404", "StatiCa 26.1.0.5973",
					"StatiCa 26.1.2.3610", "StatiCa 26.2.0.100", "StatiCa 26.1", "Elsewhere",
				})
				{
					Directory.CreateDirectory(Path.Combine(root, name));
					File.WriteAllText(Path.Combine(root, name, ServiceLocator.ExeName), "not a real exe");
				}

				var all = ServiceLocator.FindInstalls(root);
				var offered = all.Where(i => ServiceLocator.IsUsableVersion(i.Version)).Select(i => i.Label).ToList();

				Assert.Multiple(() =>
				{
					Assert.That(all.Count, Is.EqualTo(7), "unsupported installs are still listed, so they can be named");
					Assert.That(offered, Is.EqualTo(new[] { "26.1.2.3610", "26.1.0.5973" }));
					Assert.That(all.Single(i => i.Directory.EndsWith("StatiCa 26.1")).Version, Is.EqualTo(new Version(26, 1)),
						"a folder that names no build cannot be shown to be 26.1.0.5973 or later");
				});
			}
			finally
			{
				Directory.Delete(root, recursive: true);
			}
		}
	}
}
