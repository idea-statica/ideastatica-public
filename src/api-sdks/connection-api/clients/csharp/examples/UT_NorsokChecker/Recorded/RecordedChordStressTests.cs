using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>
	/// Decisions F1 and F2 through the topology builder: the chord stresses at a brace footprint that
	/// the builder derives from the recorded loadings, not from hand-set sides and normals.
	///
	/// quick_test.ideaCon (service 26.1.0.5973, recorded in TestData/recorded/QUICK_TEST): chord M1
	/// CHS168.3/5.0 along global X, brace M2 CHS114.3/5.0 at 45 deg on top (+Z), connectedBy Begin.
	/// Load effect 1: chord End n = +10000 N, vz = -7100 N, Begin n = -17100 N. Load effect 2: the same
	/// plus chord My = -100 kN.m at End and +100 kN.m at Begin (a bending moment of -100 kN.m through the node).
	/// IDEA loadings are actions on the node: +N at Begin is compression of the chord, +N at End tension.
	///
	/// Hand values: internal N = (End - Begin)/2 = (10000 - (-17100))/2 = 13550 N tension;
	/// D = 0.1683 m, t = 0.005 m, d_i = 0.1583 m, A = pi/4 (D^2 - d_i^2) = 2.5652e-3 m^2, sigma_a = 13550 / A = 5.2826 MPa;
	/// internal My = (End - Begin)/2 = (-100000 - 100000)/2 = -100000 N.m; the brace plane normal is
	/// n_b = unit(ex x bx) = (0,-1,0) so M_ip = My . n_b = +100000 N.m; R = 0.08415 m,
	/// I = pi/64 (D^4 - d_i^4) = 8.5585e-6 m^4, sigma_my = M_ip * side * R / I = 100000 * 0.08415 / 8.5585e-6 = 983.2 MPa
	/// with side +1 for a brace on top and -983.2 MPa for one below (compression positive at the footprint).
	/// </summary>
	[TestFixture]
	public class RecordedChordStressTests
	{
		private const double SigmaMyMPa = 983.24;

		private static ChordStressRow Stress(JointTopology topo, int leId, string brace = "M2")
			=> topo.ChordStresses.Single(le => le.Id == leId).Rows.Single(r => r.Name == brace);

		[Test]
		public async Task TheTopologyBuiltFromTheRecordedModel_GivesTheAxialAndBendingStressesOfTheChord()
		{
			using var m = await RecordedModel.OpenAsync(RecordedModel.QuickTest);
			var joint = await m.ReadJointAsync(1);
			var topo = joint.BuildTopology();

			var le1 = Stress(topo, 1);
			var le2 = Stress(topo, 2);
			Assert.Multiple(() =>
			{
				Assert.That(m.Server.Misses, Is.Empty);
				Assert.That(topo.ChordStresses.Select(le => le.Id), Is.EqualTo(new[] { 1, 2 }), "rig: both load effects");
				Assert.That(topo.BracesMeta.Single().Side, Is.EqualTo(1), "rig: the brace is on top");

				Assert.That(le1.NChord, Is.EqualTo(13550).Within(1e-6), "LE1 chord N [N]");
				Assert.That(le1.SigmaA / 1e6, Is.EqualTo(5.2826).Within(0.005), "LE1 sigma_a [MPa]");
				Assert.That(le1.MipChord, Is.EqualTo(0).Within(1e-6), "LE1 has no chord moment");
				Assert.That(le1.SigmaMy, Is.EqualTo(0).Within(1e-3));

				Assert.That(le2.NChord, Is.EqualTo(13550).Within(1e-6), "LE2 chord N [N]");
				Assert.That(le2.MipChord, Is.EqualTo(100000).Within(1e-6), "LE2 M_ip [N.m]");
				Assert.That(le2.SigmaMy / 1e6, Is.EqualTo(SigmaMyMPa).Within(0.5), "LE2 sigma_my [MPa], the F1/F2 check");
				Assert.That(le2.SigmaA / 1e6, Is.EqualTo(5.2826).Within(0.005), "LE2 sigma_a [MPa]");
			});
		}

		/// <summary>
		/// The recorded loads on a synthetic joint with a second brace on the other face of the chord: the
		/// brace on top has +983 MPa and the one below -983 MPa, whichever of the two the builder takes as +side.
		/// </summary>
		[TestCase(90.0, TestName = "M2 on top, M3 below")]
		[TestCase(270.0, TestName = "M2 below, M3 on top")]
		public async Task TheSignOfSigmaMyFollowsTheSideOfTheBrace(double psiOfM2Deg)
		{
			using var m = await RecordedModel.OpenAsync(RecordedModel.QuickTest);
			var joint = await m.ReadJointAsync(1);
			var topo = SyntheticJoint.Build(new[]
			{
				SyntheticJoint.Chord(168.3, 5.0),
				SyntheticJoint.Brace(2, "M2", 45.0, psiOfM2Deg, 114.3, 5.0),
				SyntheticJoint.Brace(3, "M3", 45.0, psiOfM2Deg + 180.0, 114.3, 5.0),
			}, joint.ActiveLoadEffects.ToArray());

			double onTop = psiOfM2Deg == 90.0 ? 1.0 : -1.0;
			var m2 = Stress(topo, 2, "M2");
			var m3 = Stress(topo, 2, "M3");
			Assert.Multiple(() =>
			{
				Assert.That(topo.BracesMeta.Select(b => b.Side).Distinct().Count(), Is.EqualTo(2), "rig: the braces are on opposite faces");
				Assert.That(m2.NChord, Is.EqualTo(13550).Within(1e-6));
				Assert.That(m2.SigmaMy / 1e6, Is.EqualTo(onTop * SigmaMyMPa).Within(0.5), "M2");
				Assert.That(m3.SigmaMy / 1e6, Is.EqualTo(-onTop * SigmaMyMPa).Within(0.5), "M3");
			});
		}
	}
}
