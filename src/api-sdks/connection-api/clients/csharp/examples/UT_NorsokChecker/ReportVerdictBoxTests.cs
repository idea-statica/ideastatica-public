using System.Reflection;
using System.Windows;
using System.Windows.Media;
using NorsokChecker;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The verdict box of the real MainWindow, built off-screen. Grey means N/A in this app, so a joint
	/// that was checked and only has notes must not get the grey (or any) verdict box.
	/// </summary>
	[TestFixture]
	public class ReportVerdictBoxTests
	{
		private static MainWindow Show(JointTopology topo)
		{
			if (Application.Current == null)
				new App().InitializeComponent();
			var win = new MainWindow();
			typeof(MainWindow).GetMethod("ShowJoint64Verdict", BindingFlags.NonPublic | BindingFlags.Instance)!
				.Invoke(win, new object[] { topo });
			return win;
		}

		[Test, Apartment(ApartmentState.STA)]
		public void ANotesOnlyJointGetsAPlainListNotAGreyBox()
		{
			var (topo, _) = ReportNotesTests.Joint(30.0, withWarning: false);
			var win = Show(topo);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Status, Is.EqualTo("OK"), "rig: no warning");
				Assert.That(topo.Verdict.Notes, Has.Count.EqualTo(1), "rig: one note");
				Assert.That(win.Pnl64Verdict.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(win.Pnl64Verdict.Background, Is.EqualTo(Brushes.Transparent), "a coloured box");
				Assert.That(((SolidColorBrush)win.Lbl64VerdictTitle.Foreground).Color,
					Is.Not.EqualTo(((SolidColorBrush)win.FindResource("VerdictNaFg")).Color).And
						.Not.EqualTo(((SolidColorBrush)win.FindResource("VerdictFailFg")).Color));
				Assert.That(win.Lbl64VerdictTitle.Text, Is.EqualTo("ⓘ 1 note(s)"));
				Assert.That(win.Lbl64VerdictBody.Visibility, Is.EqualTo(Visibility.Collapsed));
				Assert.That(win.Lst64Notes.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(win.Lst64Conditions.ItemsSource, Is.Empty);
			});
			win.Close();
		}

		[Test, Apartment(ApartmentState.STA)]
		public void WithAWarningTheNotesAreAQuietListInsideItsBoxAndNotInTheTitle()
		{
			var (topo, _) = ReportNotesTests.Joint(30.0, withWarning: true);
			var win = Show(topo);

			Assert.Multiple(() =>
			{
				Assert.That(topo.Verdict.Warnings, Has.Count.EqualTo(1), "rig: one warning");
				Assert.That(win.Lbl64VerdictTitle.Text, Does.Contain("1 assumption(s)").And.Contain("⚠"));
				Assert.That(win.Pnl64Verdict.Background, Is.EqualTo(win.FindResource("VerdictPartialBg")));
				Assert.That(win.Lst64Notes.Visibility, Is.EqualTo(Visibility.Visible));
				Assert.That(((IEnumerable<string>)win.Lst64Notes.ItemsSource).Single(),
					Does.StartWith("ⓘ  ").And.Contain("K gap g = 30.0 mm"));
				Assert.That(((IEnumerable<string>)win.Lst64Conditions.ItemsSource).Single(), Does.StartWith("⚠"));
			});
			win.Close();
		}
	}
}
