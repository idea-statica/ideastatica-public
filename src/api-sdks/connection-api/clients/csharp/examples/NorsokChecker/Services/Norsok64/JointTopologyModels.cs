using IdeaStatiCa.Api.Connection.Model;

namespace NorsokChecker.Services.Norsok64
{
	/// <summary>
	/// Cross-section info for the joint topology. D/T in mm (from the cross-section geometry),
	/// fy/fu in Pa (SI, straight from the project's steel material the section names).
	/// </summary>
	public sealed class JointSectionInfo
	{
		public string? Name { get; set; }
		public double? D { get; set; }          // mm
		public double? T { get; set; }          // mm

		/// <summary>
		/// The section's TYPE is tubular. Says nothing about whether D/T could be read — those are
		/// two different reasons to reject a member and they used to be merged into this one flag,
		/// which made the app report "not CHS (CHS 219.1/10)" about a section that plainly is one.
		/// Use <see cref="HasDimensions"/> for the geometry, or <see cref="RejectReason"/> for both.
		/// </summary>
		public bool IsCHS { get; set; }

		/// <summary>What the section is when it is not a circular tube, for the rejection message.</summary>
		public string? TypeName { get; set; }

		/// <summary>
		/// Why <see cref="Fy"/> is unknown, when it is: no material name, or a material the project
		/// does not hold. Null when f_y was found.
		/// </summary>
		public string? MaterialNote { get; set; }

		/// <summary>
		/// Why the dimensions could not be read, when they could not — a unit-free sentence
		/// <see cref="RejectReason"/> quotes.
		/// </summary>
		public string? GeomNote { get; set; }

		public double? Fy { get; set; }         // Pa
		public double? Fu { get; set; }         // Pa
		public string? MaterialName { get; set; }

		/// <summary>D and T are both known.</summary>
		public bool HasDimensions => D is > 0 && T is > 0;

		/// <summary>
		/// Why §6.4 cannot use this section, or null when it can. Two distinct answers: a section that is not tubular at all, and a
		/// tubular one whose dimensions could not be read.
		/// </summary>
		public string? RejectReason(string label)
		{
			string nm = string.IsNullOrEmpty(Name) ? "?" : Name!;
			if (!IsCHS)
				return $"{label}: {nm} is {TypeName ?? "an unknown type"} — NORSOK 6.4 applies to "
					+ "tubular (circular hollow) sections only.";
			if (!HasDimensions)
				return $"{label}: {nm} is tubular but its D/T are unknown — "
					+ (GeomNote ?? "dimensions could not be read from the model") + ".";
			return null;
		}
	}

	/// <summary>
	/// One member's geometry + meta as the topology code consumes it — flattened from the REST
	/// member payload. SI: origin/axes/offsets in metres.
	/// </summary>
	public sealed class JointMemberData
	{
		public int Id { get; set; }
		public string Name { get; set; } = "";
		public bool IsContinuous { get; set; }
		public bool IsBearing { get; set; }
		public ConMemberConnectedByEnum ConnectedBy { get; set; }
		public ConMemberForcesInEnum ForcesIn { get; set; } = ConMemberForcesInEnum.Node;
		/// <summary>model.x — distance along the axis for forcesIn=Position (m)</summary>
		public double ModelX { get; set; }
		public Vec3 Origin { get; set; }
		public Vec3 AxisX { get; set; }
		public Vec3 AxisY { get; set; }
		public Vec3 AxisZ { get; set; }
		public double OffsetEx { get; set; }
		public double OffsetEy { get; set; }
		public double OffsetEz { get; set; }
		public JointSectionInfo Section { get; set; } = new();

		/// <summary>Map a typed API member + its section into the topology input.</summary>
		public static JointMemberData FromConMember(ConMember m, JointSectionInfo section)
		{
			var p = m.Position;
			return new JointMemberData
			{
				Id = m.Id,
				Name = m.Name ?? $"Member {m.Id}",
				IsContinuous = m.IsContinuous,
				IsBearing = m.IsBearing,
				ConnectedBy = m.ConnectedBy,
				ForcesIn = m.Model?.ForcesIn ?? ConMemberForcesInEnum.Node,
				ModelX = m.Model?.X ?? 0.0,
				Origin = ToVec(p?.Origin),
				AxisX = ToVec(p?.AxisX),
				AxisY = ToVec(p?.AxisY),
				AxisZ = ToVec(p?.AxisZ),
				OffsetEx = p?.OffsetEx ?? 0.0,
				OffsetEy = p?.OffsetEy ?? 0.0,
				OffsetEz = p?.OffsetEz ?? 0.0,
				Section = section,
			};
		}

		private static Vec3 ToVec(IdeaRS.OpenModel.Geometry3D.Vector3D? v) =>
			v == null ? Vec3.Zero : new Vec3(v.X, v.Y, v.Z);
	}

	/// <summary>Per-brace geometry/meta.</summary>
	public sealed class BraceMeta
	{
		public string Name { get; set; } = "";
		public JointSectionInfo Section { get; set; } = new();
		public double ThetaDeg { get; set; }
		public double? Beta { get; set; }

		/// <summary>
		/// The largest angle, in degrees, between this brace's plane (chord axis + brace axis) and the
		/// plane of any other brace; 0 for a single brace. §6.4.2's ±15° is judged on this angle.
		/// </summary>
		public double CoplanarDevDeg { get; set; }

		/// <summary>
		/// The brace's perpendicular distance from the evaluation plane, in metres — measured from
		/// the plane THROUGH THE CHORD AXIS, not from the plane through the work point.
		///
		/// That distinction is the point. It used to be |ecc_brace·n|, distance from the work
		/// point, which made a rigidly displaced joint read as every brace being out of plane: the
		/// braces stayed perfectly coplanar, their common plane was merely offset, and the
		/// connection was rejected with no check run. It is now
		/// |ecc_brace·n − ecc_chord·n| (see JointTopologyBuilder), so a rigid translation cancels
		/// and moving the chord by −e reads the same as moving every brace by +e.
		///
		/// This is what the >5 mm gate judges. The plane's own displacement is
		/// <see cref="JointTopology.PlaneOffsetM"/> and is reported, not judged.
		/// </summary>
		public double OopOffsetM { get; set; }
		public bool IsCHS { get; set; }
		/// <summary>+1 = +ey chord face, -1 = -ey face</summary>
		public int Side { get; set; } = 1;
	}

	/// <summary>The angle in degrees between the planes (about the chord axis) of braces A and B.</summary>
	public sealed record BracePlaneAngle(string A, string B, double Deg);

	/// <summary>Toe-to-toe gap between two same-face braces.</summary>
	public sealed class BraceGap
	{
		public string A { get; set; } = "";
		public string B { get; set; } = "";
		public double GapM { get; set; }
		public int Side { get; set; }           // +1 / -1
		public bool Adjacent { get; set; }

		/// <summary>
		/// False when a diameter the gap depends on (the chord's, or either brace's) was not known,
		/// so GapM is arithmetic on a missing value rather than a measurement.
		///
		/// A missing D taken as 0 shortens the foot to nothing and moves the landing point, and the
		/// toe-to-toe subtraction then comes out NEGATIVE — reported as "feet overlap, out of 6.4
		/// gap rules". A conclusion about geometry drawn from the absence of geometry is worse than
		/// admitting the gap is unknown.
		/// </summary>
		public bool Known { get; set; } = true;
	}

	/// <summary>
	/// One load effect's node-equilibrium residual: the sum of every member's force and moment
	/// about the node, which must be ~0 for loads that balance.
	///
	/// This is the self-check that the forces, axes, levers and eccentricities were read correctly
	/// — a large residual means the reading is wrong, not that the structure is. Small values are
	/// normal because the stored input is rounded.
	/// </summary>
	public sealed class NodeEquilibriumRow
	{
		public int Id { get; set; }
		public string Name { get; set; } = "";
		public Vec3 SumF { get; set; }          // N
		public Vec3 SumM { get; set; }          // N·m
		public bool Ok { get; set; }
	}

	/// <summary>
	/// Assumption-gate verdict. The conditions are
	/// <see cref="GateMessage"/> DATA, rendered by whoever shows them — see that type for why.
	/// </summary>
	public sealed class TopologyVerdict
	{
		public string Status { get; set; } = "OK";   // OK | WARNING | ERROR
		public List<GateMessage> Errors { get; set; } = new();
		public List<GateMessage> Warnings { get; set; } = new();

		/// <summary>
		/// Informational remarks about the check (a K gap outside the recommended 50 mm to D). A note
		/// never changes <see cref="Status"/>, and is not a warning: nothing is assumed or clamped.
		/// </summary>
		public List<GateMessage> Notes { get; set; } = new();
	}

	/// <summary>One brace's section forces resolved into its joint sub-plane (SI: N, N·m).</summary>
	public sealed class BraceForceRow
	{
		public string Name { get; set; } = "";
		public double NSd { get; set; }         // + tension
		public double Vip { get; set; }
		public double Vop { get; set; }
		public double Mip { get; set; }
		public double Mop { get; set; }
		public double Mtor { get; set; }
		public double SubNormalDot { get; set; }
		public int Side { get; set; } = 1;

		// ── The same loading BEFORE projection, in the member's own local axes ──
		//
		// Carried so the report can show where the checked forces came from. Until this existed the
		// report printed only the projected values under the heading "Applied forces (in the joint
		// plane)", and a reviewer holding the IDEA StatiCa model could not reconcile a single number
		// in it: these are what the application shows, those are what §6.4 is evaluated on, and
		// nothing in the document connected the two.
		//
		// Copied verbatim from the section load, in N and N·m — no arithmetic, so they cannot
		// disagree with the model, and no result reads them.
		public double LocalN { get; set; }
		public double LocalVy { get; set; }
		public double LocalVz { get; set; }
		public double LocalMx { get; set; }
		public double LocalMy { get; set; }
		public double LocalMz { get; set; }
	}

	/// <summary>
	/// One side of the chord at the joint — the section loading at one end of the continuous
	/// member, resolved into the brace's frame the same way the average is (SI: N, N·m).
	/// </summary>
	public sealed record ChordSideLoad(string Label, double N, double Mip, double Mop);

	/// <summary>Chord nominal stresses at one brace footprint, NORSOK Qf convention (Pa).</summary>
	public sealed class ChordStressRow
	{
		public string Name { get; set; } = "";
		public double SigmaA { get; set; }      // + tension
		public double SigmaMy { get; set; }     // + compression in footprint
		public double SigmaMz { get; set; }
		public double A { get; set; }
		public double I { get; set; }
		public double R { get; set; }
		public double NChord { get; set; }
		public double MipChord { get; set; }
		public double MopChord { get; set; }
		public int Side { get; set; }

		/// <summary>
		/// The two chord loadings the averages above were taken from (§6.4.3.4: "the average of the
		/// chord loads and bending moments on either side of the brace intersection"). Carried so the
		/// report can print what was averaged, not only the result — a reader holding the model
		/// could not otherwise find these numbers.
		/// </summary>
		public List<ChordSideLoad> Sides { get; set; } = new();
	}

	/// <summary>One K balancing pairing of the classifier.</summary>
	public sealed class KComponent
	{
		public string Partner { get; set; } = "";
		public double? GapM { get; set; }       // null = no gap data (falls back to 0 downstream)
		public double Q { get; set; }           // transverse force taken by this pairing [N]
		public double Frac { get; set; }        // fraction of |q_b|
	}

	/// <summary>K/Y/X classification of one brace for one load effect.</summary>
	public sealed class KyxClass
	{
		public string Name { get; set; } = "";
		public double NSd { get; set; }
		public double MipSd { get; set; }
		public double MopSd { get; set; }
		public double QTrans { get; set; }
		public double FrK { get; set; }
		public double FrX { get; set; }
		public double FrY { get; set; }
		public List<KComponent> KComponents { get; set; } = new();
		/// <summary>A unit-free remark on the split ("K with no gap data"), or empty.</summary>
		public string Note { get; set; } = "";
		/// <summary>
		/// The gate shortcut that made this brace pure K, when it applied — two percentages, so it is
		/// carried as data and written in the reader's precision when shown.
		/// </summary>
		public GateMessage? GateNote { get; set; }
	}

	/// <summary>
	/// One brace's line of the joint-wide allocation of one load effect, in newtons.
	/// <see cref="AbsQ"/> = |N·sinθ|; <see cref="K"/>, <see cref="X"/> and <see cref="Y"/> are the
	/// classifier's own shares of it (the K gate included). <see cref="Left"/> is what remains after
	/// K and is what X and Y split; <see cref="GateAbsorbed"/> is the left-over the K gate counted as
	/// K, which is then no longer left.
	/// </summary>
	public sealed record KyxBraceShare(string Name, int Side, double NSd, double ThetaDeg, double AbsQ,
		bool Tension, double K, double Left, double X, double Y, double GateAbsorbed);

	/// <summary>One chord face's K balance: Σ|q| of the tension braces, of the compression braces, and the smaller.</summary>
	public sealed record KyxFaceBalance(int Side, double SumT, double SumC, double KBal);

	/// <summary>
	/// One X pool: the left-overs of the tension (or compression) braces on each face, and the smaller
	/// of the two sums. Only pools with a brace on both faces exist.
	/// </summary>
	public sealed record KyxXPool(bool Tension, double SumPlusFace, double SumMinusFace, double XBal);

	/// <summary>
	/// The joint-level numbers of one load effect's K/Y/X allocation (N): the whole of what the
	/// classifier computed, so a reader can redo the shares by hand. <see cref="NetQ"/> is Σq and
	/// <see cref="NetY"/> is Σ sign(q)·Y; they are equal unless the K gate moved a left-over into K.
	/// </summary>
	public sealed record KyxAllocation(IReadOnlyList<KyxBraceShare> Braces, IReadOnlyList<KyxFaceBalance> Faces,
		IReadOnlyList<KyxXPool> XPools, double NetQ, double NetY);

	/// <summary>Per-load-effect wrapper used by forces / stresses / classification / checks.</summary>
	public sealed class PerLoadEffect<T>
	{
		public int Id { get; set; }
		public string Name { get; set; } = "";
		public List<T> Rows { get; set; } = new();
	}

	/// <summary>One brace's §6.4 check result within one load effect.</summary>
	public sealed class JointCheckRow
	{
		public string Name { get; set; } = "";
		public bool Skipped { get; set; }
		public string? Reason { get; set; }
		public double Util { get; set; }
		public bool Passed { get; set; }
		public bool ChordOverstressed { get; set; }
		public bool NoAxialClassification { get; set; }
		public bool WithinRange { get; set; }
		public double NRdWeighted { get; set; }  // N
		public double MRdIp { get; set; }        // N·m
		public double MRdOp { get; set; }        // N·m
		public string DomClass { get; set; } = "K";
		/// <summary>The full engine result (per-class breakdown, K terms, Qf, validity...).</summary>
		public JointResult64? Engine { get; set; }
		/// <summary>The engine input (echo for the report).</summary>
		public Joint64Input? Inputs { get; set; }
		/// <summary>Chord-stress derivation for the report.</summary>
		public ChordStressRow? ChordStress { get; set; }
		/// <summary>Classification driving the weighted resistance.</summary>
		public KyxClass? Classification { get; set; }
		/// <summary>The whole joint's allocation in this load effect, the same for every brace of it.</summary>
		public KyxAllocation? Allocation { get; set; }

		/// <summary>
		/// Stamped on the winner of <see cref="JointEnvelope.Pick"/>: the load effect this brace's
		/// governing check came from. The id is the stable key — load-effect names are user-editable
		/// and not guaranteed unique — while the name is what the user reads.
		/// </summary>
		public int GovLeId { get; set; }
		public string? GovLeName { get; set; }

		/// <summary>
		/// Stamped alongside: the state that came SECOND on this brace, and its utilisation. Null
		/// when there was none — <see cref="RunnerUpAbsence"/> then says why.
		///
		/// What a reviewer actually wants from an envelope: not the list of states, but whether the
		/// winner won by a mile or by a whisker.
		/// </summary>
		public string? RunnerUpLeName { get; set; }
		public double? RunnerUpUtil { get; set; }
		public JointEnvelope.RunnerUpAbsence RunnerUpAbsence { get; set; }
	}

	/// <summary>
	/// Full topology + per-LE analysis of one connection.
	/// </summary>
	public sealed class JointTopology
	{
		public JointMemberData? Chord { get; set; }
		public List<JointMemberData> Braces { get; set; } = new();          // all non-chord members
		public List<JointMemberData> GapBraces { get; set; } = new();       // ended members only
		public List<BraceMeta> BracesMeta { get; set; } = new();
		public List<BraceGap> Gaps { get; set; } = new();
		public TopologyVerdict Verdict { get; set; } = new();
		public bool Coplanar { get; set; } = true;

		/// <summary>The pair of braces whose planes are furthest apart, with that angle; null with fewer than two braces.</summary>
		public BracePlaneAngle? WidestPlanePair { get; set; }
		public List<string> PlaneOutliers { get; set; } = new();
		public List<string> EvalOutliers { get; set; } = new();
		public string? PlaneFitBasis { get; set; }

		/// <summary>
		/// The coplanarity tolerance the plane fit used, in degrees — as a NUMBER, so the view can
		/// typeset it (2°) instead of the engine baking "2deg" into a sentence.
		///
		/// It is a TOOL setting, not a NORSOK requirement: §6.4 gives no value for it. The report has
		/// to say so, because the string used to print beside genuine clause references with nothing
		/// marking it as ours — the same normative/informative confusion the review warned about.
		/// </summary>
		public double PlaneFitTolDeg { get; set; }

		/// <summary>
		/// Where the evaluation plane sits, in metres along its own normal, measured from the work
		/// point. Taken from the CHORD's eccentricity: the plane passes through the chord axis.
		///
		/// Zero for an ordinary joint. Non-zero means the whole joint is modelled off the work
		/// point, which is a real feature of the model and is reported rather than judged — a rigid
		/// displacement is not a defect, and §6.4 gives no limit for it. It is the per-brace
		/// distance FROM this plane (<see cref="BraceMeta.OopOffsetM"/>) that the gate measures.
		/// </summary>
		public double PlaneOffsetM { get; set; }

		/// <summary>How the plane had to be fitted, when no coplanar pair existed; null when it did.</summary>
		public GateMessage? PlaneWarn { get; set; }
		public double PlaneSpread { get; set; }
		public Vec3 Ex { get; set; }             // chord axis (unit)
		public Vec3 Ey { get; set; }             // in-plane axis (unit)
		public Vec3 NPlane { get; set; }         // joint-plane normal (unit)

		public List<PerLoadEffect<BraceForceRow>> BraceForces { get; set; } = new();
		public List<PerLoadEffect<ChordStressRow>> ChordStresses { get; set; } = new();
		public List<PerLoadEffect<KyxClass>> Classification { get; set; } = new();
		/// <summary>The joint-wide allocation behind <see cref="Classification"/>, by load-effect id.</summary>
		public Dictionary<int, KyxAllocation> Allocations { get; set; } = new();

		/// <summary>
		/// Node-equilibrium residual per load effect. One row per LE, in the same order as
		/// <see cref="JointChecks"/>.
		/// </summary>
		public List<NodeEquilibriumRow> Equilibrium { get; set; } = new();
		public List<PerLoadEffect<JointCheckRow>> JointChecks { get; set; } = new();
	}
}
