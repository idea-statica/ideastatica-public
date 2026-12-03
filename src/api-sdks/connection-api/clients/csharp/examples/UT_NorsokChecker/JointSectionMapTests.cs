using IdeaRS.OpenModel.Material;
using IdeaStatiCa.Api.Connection.Model.Material;
using NorsokChecker.Services.Norsok64;

namespace UT_NorsokChecker
{
	/// <summary>
	/// The section map: D/T from the geometry, f_y/f_u from the steel material the section names,
	/// and nothing invented when either is missing.
	/// </summary>
	[TestFixture]
	public class JointSectionMapTests
	{
		private static MatSteelEc2 S355() => new()
		{
			Name = "S 355", fy = 355e6, fu = 490e6, fy40 = 335e6, fu40 = 470e6,
		};

		private static ConCrossSection Library(int id, string name, string? material) => new()
		{
			Id = id, Name = name,
			Definition = new ConCrossSectionLibraryDefinition { MprlName = name, MaterialName = material },
		};

		private static Dictionary<int, JointSectionInfo> Map(ConCrossSection cs, ConCrossSectionGeometry? geo,
			IEnumerable<object>? steel = null, string? geoError = null, string? steelError = null) =>
			JointSectionMap.FromCrossSections(new[] { new SectionSource(cs, geo, geoError) },
				steel ?? new object[] { S355() }, steelError);

		[Test]
		public void ATube_GetsItsDimensionsAndItsMaterialByName()
		{
			var s = Map(Library(1, "PIPE127STD", "S 355"), TubeFromGeometryTests.Tube(141.0, 6.5))[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.IsCHS, Is.True);
				Assert.That(s.D, Is.EqualTo(141.0).Within(0.001));
				Assert.That(s.T, Is.EqualTo(6.5).Within(0.001));
				Assert.That(s.HasDimensions, Is.True);
				Assert.That(s.MaterialName, Is.EqualTo("S 355"));
				Assert.That(s.Fy, Is.EqualTo(355e6));
				Assert.That(s.Fu, Is.EqualTo(490e6));
				Assert.That(s.MaterialNote, Is.Null);
				Assert.That(s.RejectReason("M1"), Is.Null);
			});
		}

		/// <summary>The dimensions come from the geometry, whatever the name says: 'CHS 500/20' is a 141 x 6.5 tube here.</summary>
		[Test]
		public void TheNameIsNotRead()
		{
			var s = Map(Library(1, "CHS 500/20", "S 355"), TubeFromGeometryTests.Tube(141.0, 6.5))[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.D, Is.EqualTo(141.0).Within(0.001));
				Assert.That(s.T, Is.EqualTo(6.5).Within(0.001));
			});
		}

		[Test]
		public void AParametricSection_TakesItsMaterialFromItsDefinition()
		{
			var cs = new ConCrossSection
			{
				Id = 5, Name = "CHS30,3",
				Definition = new ConCrossSectionParametricDefinition { ShapeType = "SteelTubeShape", MaterialName = "S 355" },
			};

			var s = Map(cs, TubeFromGeometryTests.Tube(30.0, 3.0))[5];

			Assert.Multiple(() =>
			{
				Assert.That(s.D, Is.EqualTo(30.0).Within(0.001));
				Assert.That(s.Fy, Is.EqualTo(355e6));
			});
		}

		[Test]
		public void AWallOver40mm_TakesTheThickWallStrengths()
		{
			var s = Map(Library(1, "thick", "S 355"), TubeFromGeometryTests.Tube(600.0, 50.0))[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.T, Is.EqualTo(50.0).Within(0.001));
				Assert.That(s.Fy, Is.EqualTo(335e6));
				Assert.That(s.Fu, Is.EqualTo(470e6));
			});
		}

		[Test]
		public void AWallOfExactly40mm_TakesTheThinWallStrengths()
		{
			var s = Map(Library(1, "t40", "S 355"), TubeFromGeometryTests.Tube(600.0, 40.0))[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.Fy, Is.EqualTo(355e6));
				Assert.That(s.Fu, Is.EqualTo(490e6));
			});
		}

		[Test]
		public void TheMaterialIsMatchedByNameWhateverTheCase()
		{
			var s = Map(Library(1, "x", " s 355 "), TubeFromGeometryTests.Tube(141.0, 6.5))[1];

			Assert.That(s.Fy, Is.EqualTo(355e6));
		}

		/// <summary>No default 355: a material the project does not hold leaves f_y unknown and says why.</summary>
		[Test]
		public void AMaterialTheProjectDoesNotHold_LeavesFyUnknown()
		{
			var s = Map(Library(1, "PIPE127STD", "S 460"), TubeFromGeometryTests.Tube(141.0, 6.5))[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.Fy, Is.Null);
				Assert.That(s.Fu, Is.Null);
				Assert.That(s.MaterialName, Is.EqualTo("S 460"));
				Assert.That(s.MaterialNote, Does.Contain("S 460").And.Contain("not among the steel materials"));
				Assert.That(s.D, Is.EqualTo(141.0).Within(0.001), "the geometry is still read");
			});
		}

		[Test]
		public void ASectionWithoutAMaterialName_LeavesFyUnknown()
		{
			var geo = TubeFromGeometryTests.Tube(141.0, 6.5);
			geo.Components[0].MaterialName = null;

			var s = Map(Library(1, "PIPE127STD", null), geo)[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.Fy, Is.Null);
				Assert.That(s.MaterialNote, Does.Contain("names no material"));
			});
		}

		[Test]
		public void SteelMaterialsThatCouldNotBeRead_LeaveFyUnknownAndSayWhy()
		{
			var s = Map(Library(1, "PIPE127STD", "S 355"), TubeFromGeometryTests.Tube(141.0, 6.5),
				steel: Array.Empty<object>(), steelError: "HTTP 500")[1];

			Assert.Multiple(() =>
			{
				Assert.That(s.Fy, Is.Null);
				Assert.That(s.MaterialNote, Does.Contain("could not be read").And.Contain("HTTP 500"));
			});
		}

		[Test]
		public void ASectionThatIsNotATube_SaysWhyItIsNotAssessed()
		{
			var rhs = TubeFromGeometryTests.Geo(TubeFromGeometryTests.Comp(
				TubeFromGeometryTests.Line(-0.05, -0.05, 0.05, -0.05),
				TubeFromGeometryTests.Circle(0.03)));

			var s = Map(Library(2, "RHS CF 100x50x3", "S 355"), rhs)[2];

			string? why = s.RejectReason("M3");
			Assert.Multiple(() =>
			{
				Assert.That(s.IsCHS, Is.False);
				Assert.That(s.HasDimensions, Is.False);
				Assert.That(why, Does.Contain("M3").And.Contain("RHS CF 100x50x3"));
				Assert.That(why, Does.Contain("not a circular tube").And.Contain("straight segments"));
				Assert.That(why, Does.Contain("tubular (circular hollow) sections only"));
			});
		}

		[Test]
		public void AnOval_IsNotAssessed_WithAReason()
		{
			var oval = TubeFromGeometryTests.Geo(TubeFromGeometryTests.Comp(
				TubeFromGeometryTests.Oval(0.15, 0.05), TubeFromGeometryTests.Circle(0.03)));

			var s = Map(Library(3, "oval", "S 355"), oval)[3];

			Assert.Multiple(() =>
			{
				Assert.That(s.IsCHS, Is.False);
				Assert.That(s.RejectReason("M2"), Does.Contain("not one circle"));
			});
		}

		[Test]
		public void AGeometryThatCouldNotBeRead_IsNotAssessed_WithAReason()
		{
			var s = Map(Library(4, "PIPE127STD", "S 355"), geo: null, geoError: "HTTP 404")[4];

			string? why = s.RejectReason("M1");
			Assert.Multiple(() =>
			{
				Assert.That(s.IsCHS, Is.False);
				Assert.That(why, Does.Contain("geometry could not be read").And.Contain("HTTP 404"));
			});
		}

		[Test]
		public void EverySectionOfTheProjectIsInTheMap()
		{
			var map = JointSectionMap.FromCrossSections(new[]
			{
				new SectionSource(Library(1, "a", "S 355"), TubeFromGeometryTests.Tube(141.0, 6.5)),
				new SectionSource(Library(7, "b", "S 355"), TubeFromGeometryTests.Tube(76.0, 3.5)),
			}, new object[] { S355() });

			Assert.That(map.Keys, Is.EquivalentTo(new[] { 1, 7 }));
		}
	}
}
