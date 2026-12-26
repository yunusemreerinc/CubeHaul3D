using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 21 (docs/LEVEL_EDITOR.md): the level editor's "Test in Play Mode". A level sent to Play Mode is what the game
    /// scene plays on start, on the start screen, with the theme menu closed; it is taken once; an unplayable one is
    /// refused with a warning and the game starts as usual. Task 59: the same for a level of every mechanic, and a boss.
    /// </summary>
    public class EditorTestLevelTests
    {
        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.DestroyImmediate(scene.Root);
            scene = null;
            if (File.Exists(EditorTestLevel.FilePath)) File.Delete(EditorTestLevel.FilePath);
            if (File.Exists(EditorTestLevel.BossFilePath)) File.Delete(EditorTestLevel.BossFilePath);
        }

        GameSessionDriver Launch()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.UseThemes(Gameplay.Themes.ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json")));
            scene.Home.ShowOnStart = true; // as in the game scene (Task 30)
            return driver;
        }

        [UnityTest]
        public IEnumerator ALevelFromTheEditorIsPlayedOnStart()
        {
            // A level made in the editor: a picture's level, generated, never added to the catalog.
            LevelDraft draft = LevelDraft.FromDefinition(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").Get("letter-a"));
            draft.LevelId = "editor-test";
            draft.Name = "Editor Test";
            draft.SetCell(0, 0, 1);
            draft.Generate();
            Assert.That(draft.Problems(), Is.Empty, string.Join("\n", draft.Problems()));
            EditorTestLevel.Put(draft.ToJson());
            Assert.That(EditorTestLevel.IsPending, Is.True);

            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(driver.IsTestLevel, Is.True);
            Assert.That(driver.Level.LevelId, Is.EqualTo("editor-test"));
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Start), "on the start screen");
            Assert.That(scene.SessionControls.Title.text, Is.EqualTo("Editor Test"));
            Assert.That(scene.Menu.IsOpen, Is.False, "the theme menu stays closed");
            Assert.That(scene.Home.IsOpen, Is.False, "Home too: the level plays at once");
            Assert.That(EditorTestLevel.IsPending, Is.False, "taken once");
            Assert.That(driver.Session.Game.Board.Remaining, Is.EqualTo(draft.CubeCount));
        }

        static readonly string[] EveryMechanic = { "mystery", "ice", "keys", "multiColor", "stacked", "roads", "bigTrucks", "challenge" };

        /// <summary>Task 59: a level of every mechanic, made with the editor's own tools, plays in the game scene.</summary>
        [UnityTest]
        public IEnumerator ALevelOfEveryMechanicMadeInTheEditorIsPlayed([ValueSource(nameof(EveryMechanic))] string mechanic)
        {
            LevelDraft draft = MechanicTemplates.Create(mechanic);
            draft.ThemeId = "animals";
            EditorTestLevel.Put(draft.ToJson());
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(driver.IsTestLevel, Is.True);
            Assert.That(driver.Level.LevelId, Is.EqualTo(draft.LevelId));
            Assert.That(driver.Level.Rules.Has(mechanic), Is.True);
            Assert.That(driver.Session.Game.Board.Remaining, Is.EqualTo(draft.CubeCount + draft.StackedCubes.Count), "both layers");
        }

        [UnityTest]
        public IEnumerator ABossMadeInTheEditorIsPlayed()
        {
            var boss = new BossDraft { BossId = "editor-boss", Name = "Editor Boss" };
            boss.SetTheme("animals");
            boss.AddStage(MechanicTemplates.Create("ice"), "Melt the ice.");
            boss.AddStage(MechanicTemplates.Create("keys"), "Open the locks.");
            EditorTestLevel.PutBoss(boss.ToJson());
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(File.Exists(EditorTestLevel.BossFilePath), Is.False, "taken once");
            Assert.That(driver.Level.LevelId, Is.EqualTo("my-ice-level"), "its first stage");
        }

        [UnityTest]
        public IEnumerator AnUnplayableLevelIsRefusedAndTheGameStartsAsUsual()
        {
            LevelDraft draft = LevelDraft.FromDefinition(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").Get("letter-a"));
            draft.SetCell(0, 0, 1); // the tray is gone: not generated again
            EditorTestLevel.Put(draft.ToJson());
            LogAssert.Expect(LogType.Warning, new Regex("could not be played"));
            GameSessionDriver driver = Launch();
            yield return null;
            yield return null;
            Assert.That(driver.IsTestLevel, Is.False);
            Assert.That(EditorTestLevel.IsPending, Is.False);
            Assert.That(scene.Home.IsOpen, Is.True, "the game starts as usual, on Home");
        }
    }
}
