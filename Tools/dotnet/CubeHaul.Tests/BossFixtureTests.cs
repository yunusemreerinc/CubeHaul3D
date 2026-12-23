using System.Collections.Generic;
using System.Linq;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using NUnit.Framework;

namespace CubeHaul.Tests.LevelFormat
{
    /// <summary>Boss files (Task 50): the same fixtures and expectations as Tools/level-format/tests/boss.test.ts.</summary>
    public class BossFixtureTests
    {
        static IEnumerable<string> InvalidFiles() => Fixtures.Files("boss-fixtures/invalid");
        static IEnumerable<string> ValidFiles() => Fixtures.Files("boss-fixtures/valid");
        static IEnumerable<string> BossFiles() => Fixtures.Files("bosses");

        [Test]
        public void EveryFixtureHasAnExpectedResultAndViceVersa()
        {
            CollectionAssert.AreEqual(Fixtures.Expected("boss-fixtures/invalid").Members.Select(m => m.Key).OrderBy(k => k, System.StringComparer.Ordinal), InvalidFiles());
            CollectionAssert.AreEqual(Fixtures.Expected("boss-fixtures/valid").Members.Select(m => m.Key).OrderBy(k => k, System.StringComparer.Ordinal), ValidFiles());
            Assert.That(BossFiles().Count(), Is.GreaterThanOrEqualTo(1));
        }

        [TestCaseSource(nameof(InvalidFiles))]
        public void InvalidFixtureIsRejectedWithExactlyTheExpectedErrors(string file)
        {
            BossReadResult result = BossValidator.Read(Fixtures.ReadRaw("boss-fixtures/invalid", file));
            Assert.That(result.Ok, Is.False);
            Assert.That(result.Boss, Is.Null);
            CollectionAssert.AreEqual(Fixtures.ExpectedKeys(Fixtures.Expected("boss-fixtures/invalid").Get(file).Get("errors")), Fixtures.Keys(result.Errors), string.Join("\n", result.Errors));
        }

        [TestCaseSource(nameof(ValidFiles))]
        public void ValidFixtureIsAcceptedWithExactlyTheExpectedWarnings(string file)
        {
            BossReadResult result = BossValidator.Read(Fixtures.ReadRaw("boss-fixtures/valid", file));
            CollectionAssert.IsEmpty(result.Errors, string.Join("\n", result.Errors));
            CollectionAssert.AreEqual(Fixtures.ExpectedKeys(Fixtures.Expected("boss-fixtures/valid").Get(file).Get("warnings")), Fixtures.Keys(result.Warnings));
            Assert.That(BossValidator.Validate(result.Boss).Ok, Is.True, "and again as built");
        }

        [TestCaseSource(nameof(BossFiles))]
        public void ACatalogBossIsInCanonicalForm(string file)
        {
            string text = Fixtures.ReadRaw("bosses", file);
            BossReadResult result = BossValidator.Read(text);
            Assert.That(result.Describe(), Is.EqualTo("no issues"));
            Assert.That(BossWriter.ToJson(result.Boss), Is.EqualTo(text));
        }
    }
}
