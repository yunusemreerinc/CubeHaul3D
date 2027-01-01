using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    public class LevelRepositoryTests
    {
        static readonly string Dir = ProjectPaths.Of("Assets/_CubeHaul/Levels/Content");
        static string File1 => File.ReadAllText(Path.Combine(Dir, "level-01-strawberry.level.json"), Encoding.UTF8);
        static string File2 => File.ReadAllText(Path.Combine(Dir, "level-02-mushroom.level.json"), Encoding.UTF8);

        [Test]
        public void LoadsTheTenLevelsInPlayOrder()
        {
            LevelRepository repo = LevelRepository.LoadDirectory(Dir);
            Assert.That(repo.HasErrors, Is.False, string.Join("\n", repo.Errors));
            // The ten from cube-hunt first, in its order, then CubeHaul's own levels (Task 20), then the starter pack (Task 22).
            CollectionAssert.AreEqual(CubeHuntLevels.Ids, repo.LevelIds.Take(10));
            // (number-1 … number-3 and every other Numbers, Math, Geometry, Elements and Planets level are on the shelf.)
            CollectionAssert.AreEqual(new[] { "fish", "car", "bus", "letter-a", "letter-b", "letter-c" }, repo.LevelIds.Skip(10).Take(6));
            // Task 22's files (letter-d … letter-h among them, since remade as cube-hunt's characters), then letter-i … letter-z.
            CollectionAssert.AreEqual(StarterPack.Ids
                .Concat("defgh".Select(c => "letter-" + c))
                .Concat("ijklmnopqrstuvwxyz".Select(c => "letter-" + c))
                .Concat(StarterPack.FruitIds.Take(10))
                .Concat(StarterPack.FoodIds.Take(11))
                .Concat(StarterPack.FruitIds.Skip(10).Take(12))
                .Concat(StarterPack.FoodIds.Skip(11).Take(12))
                .Concat(StarterPack.AnimalIds.Take(16))
                .Concat(StarterPack.NatureIds.Take(15))
                .Concat(StarterPack.VehicleIds.Take(16))
                .Concat(new[] { "fruit-strawberry" })
                // The ten levels each of these themes took from LevelsToBeAdded, after every earlier file (the shelf's too).
                .Concat(StarterPack.AnimalIds.Skip(16).Take(10))
                .Concat(StarterPack.NatureIds.Skip(15).Take(10))
                .Concat(StarterPack.VehicleIds.Skip(16).Take(10))
                .Concat(StarterPack.FruitIds.Skip(23).Take(10))
                .Concat(StarterPack.FoodIds.Skip(23).Take(10))
                // Then the thirty each took from LevelsToBeAdded's active-theme-expansion-2, -3 and -4, after every earlier file.
                .Concat(StarterPack.AnimalIds.Skip(26).Take(30))
                .Concat(StarterPack.NatureIds.Skip(25).Take(30))
                .Concat(StarterPack.VehicleIds.Skip(26).Take(30))
                .Concat(StarterPack.FruitIds.Skip(33).Take(30))
                .Concat(StarterPack.FoodIds.Skip(33).Take(30))
                // Then the ten each took from active-theme-expansion-5, after every earlier file.
                .Concat(StarterPack.AnimalIds.Skip(56).Take(10))
                .Concat(StarterPack.NatureIds.Skip(55).Take(10))
                .Concat(StarterPack.VehicleIds.Skip(56).Take(10))
                .Concat(StarterPack.FruitIds.Skip(63).Take(10))
                .Concat(StarterPack.FoodIds.Skip(63).Take(10))
                // Then the ten each took from active-theme-expansion-6, after every earlier file.
                .Concat(StarterPack.AnimalIds.Skip(66).Take(10))
                .Concat(StarterPack.NatureIds.Skip(65).Take(10))
                .Concat(StarterPack.VehicleIds.Skip(66).Take(10))
                .Concat(StarterPack.FruitIds.Skip(73).Take(10))
                .Concat(StarterPack.FoodIds.Skip(73).Take(10))
                // And the ten each took from active-theme-expansion-7, after every earlier file.
                .Concat(StarterPack.AnimalIds.Skip(76).Take(10))
                .Concat(StarterPack.NatureIds.Skip(75).Take(10))
                .Concat(StarterPack.VehicleIds.Skip(76).Take(10))
                .Concat(StarterPack.FruitIds.Skip(83).Take(10))
                .Concat(StarterPack.FoodIds.Skip(83).Take(10))
                // Then Task 60's sixty with mechanics, in its plan's order, the forty-eight more animals and last the twenty-four more dishes.
                .Concat(ContentPackTests.PlannedIds)
                .Concat(StarterPack.MoreAnimalIds)
                .Concat(StarterPack.MoreFoodIds)
                // The six Turkish letters, and the small letters l to ü.
                .Concat(StarterPack.TurkishLetterIds)
                .Concat(StarterPack.SmallLetterIds)
                // The twenty each took from active-theme-expansion-8 and -9.
                .Concat(StarterPack.AnimalIds.Skip(134).Take(20))
                .Concat(StarterPack.NatureIds.Skip(85).Take(20))
                .Concat(StarterPack.VehicleIds.Skip(86).Take(20))
                .Concat(StarterPack.FruitIds.Skip(93).Take(20))
                .Concat(StarterPack.FoodIds.Skip(117).Take(20))
                // The twenty-six animals that bring Animals to two hundred, the seventy-four sights that bring Nature there,
                // the seventy-four that bring Cars there, the twelve that bring Food to a hundred and fifty, and last the twenty-four
                // that bring Fruits there.
                .Concat(StarterPack.AnimalsTo200Ids)
                .Concat(StarterPack.NatureTo200Ids)
                .Concat(StarterPack.CarsTo200Ids)
                .Concat(StarterPack.FoodTo150Ids)
                .Concat(StarterPack.FruitsTo150Ids), repo.LevelIds.Skip(16));
            // Animals, Nature, Cars, Letters, Fruits and Food (965 played) and cube-hunt's retired Strawberry; the other
            // themes are on the shelf.
            Assert.That(repo.Count, Is.EqualTo(966));
            Assert.That(repo.IndexOf("cat"), Is.EqualTo(4));
            Assert.That(repo.GetAt(4).Name, Is.EqualTo("Cat"));
            Assert.That(repo.Get("ringed-planet").Picture.Width, Is.EqualTo(48));
        }

        [Test]
        public void ABadFileIsLeftOutAndReportedByName()
        {
            LevelRepository repo = LevelRepository.Load(new[]
            {
                new LevelSource("level-01.json", File1),
                new LevelSource("broken.json", "{ \"schemaVersion\": 1, }"),
                new LevelSource("level-02.json", File2),
            });
            CollectionAssert.AreEqual(new[] { "strawberry", "mushroom" }, repo.LevelIds);
            Assert.That(repo.Errors.Count, Is.EqualTo(1));
            Assert.That(repo.Errors[0].SourceName, Is.EqualTo("broken.json"));
            Assert.That(repo.Errors[0].Issues[0].Code, Is.EqualTo(IssueCodes.JsonSyntax));

            var e = Assert.Throws<LevelLoadException>(() => repo.ThrowIfErrors());
            StringAssert.Contains("1 level file could not be loaded", e.Message);
            StringAssert.Contains("broken.json", e.Message);
            StringAssert.Contains("JSON_SYNTAX at (root)", e.Message);
            StringAssert.Contains("line 1, column", e.Message);
        }

        [Test]
        public void ASecondLevelWithTheSameIdIsRejected()
        {
            LevelRepository repo = LevelRepository.Load(new[] { new LevelSource("a.json", File1), new LevelSource("b.json", File1) });
            Assert.That(repo.Count, Is.EqualTo(1));
            LevelLoadError error = repo.Errors.Single();
            Assert.That(error.SourceName, Is.EqualTo("b.json"));
            Assert.That(error.Issues.Single().Code, Is.EqualTo(IssueCodes.DuplicateLevelId));
            StringAssert.Contains("\"strawberry\" is already used by level 1", error.ToString());
        }

        [Test]
        public void AnUnknownIdSaysWhichIdsExist()
        {
            LevelRepository repo = LevelRepository.Load(new[] { new LevelSource("a.json", File1) });
            Assert.That(repo.TryGet("nope", out LevelDefinition none), Is.False);
            Assert.That(none, Is.Null);
            var e = Assert.Throws<KeyNotFoundException>(() => repo.Get("nope"));
            StringAssert.Contains("known: strawberry", e.Message);
            Assert.That(repo.IndexOf("nope"), Is.EqualTo(-1));
        }
    }
}
