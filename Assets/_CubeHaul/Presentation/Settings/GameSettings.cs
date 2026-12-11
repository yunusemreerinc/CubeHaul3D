using System;
using System.IO;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Settings;
using UnityEngine;

namespace CubeHaul.Presentation.Settings
{
    /// <summary>
    /// The player's settings in the scene (Task 23, docs/FEEDBACK.md): read once, changed through <see cref="Change"/>,
    /// saved at once to their own file (persistentDataPath/settings.json) when <see cref="SaveSettings"/> is on (the game
    /// scene), kept in memory otherwise (tests, tools). A first launch on a weak device starts with the effects turned
    /// down (<see cref="PlayerSettings.SuggestedFor"/>).
    /// </summary>
    public sealed class GameSettings : MonoBehaviour
    {
        [SerializeField, Tooltip("Keep the settings in a file (persistentDataPath). Off: in memory only (tests, tools).")]
        bool saveSettings;
        [SerializeField, Tooltip("The settings file's name in Application.persistentDataPath.")]
        string settingsFile = "settings.json";

        PlayerSettings current;
        SettingsStore store;
        string filePath;

        /// <summary>After every change, with the new settings.</summary>
        public event Action<PlayerSettings> Changed;

        public bool SaveSettings
        {
            get => saveSettings;
            set => saveSettings = value;
        }

        /// <summary>Keeps the settings in this file from now on (tests). Call before they are first read.</summary>
        public void UseFile(string path)
        {
            filePath = path;
            store = null;
            current = null;
        }

        public SettingsStore Store
        {
            get
            {
                Ensure();
                return store;
            }
        }

        /// <summary>The settings now (a copy: change them with <see cref="Change"/>).</summary>
        public PlayerSettings Current => Ensure().Clone();

        public string FilePath => store?.Storage is FileProgressStorage f ? f.MainPath : null;

        /// <summary>Changes the settings, saves them and tells every listener. False if nothing changed.</summary>
        public bool Change(Action<PlayerSettings> change)
        {
            if (change == null) throw new ArgumentNullException(nameof(change));
            PlayerSettings next = Ensure().Clone();
            change(next);
            if (next.ContentEquals(current)) return false;
            current = next;
            if (!store.Save(current)) Debug.LogWarning("CubeHaul: the settings could not be saved: " + store.LastProblem, this);
            Changed?.Invoke(current.Clone());
            return true;
        }

        PlayerSettings Ensure()
        {
            if (current != null) return current;
            IProgressStorage storage;
            PlayerSettings defaults;
            if (filePath != null || saveSettings)
            {
                string path = filePath ?? Path.Combine(Application.persistentDataPath, settingsFile);
                storage = new FileProgressStorage(path);
                // A real first launch: on an older device, start with the effects turned down.
                defaults = filePath == null ? PlayerSettings.SuggestedFor(SystemInfo.systemMemorySize, SystemInfo.processorCount) : new PlayerSettings();
            }
            else
            {
                storage = new MemoryProgressStorage();
                defaults = new PlayerSettings();
            }
            store = new SettingsStore(storage);
            current = store.Load(defaults);
            ProgressLoadOutcome o = store.LastOutcome;
            if (o == ProgressLoadOutcome.Reset || o == ProgressLoadOutcome.FromBackup || o == ProgressLoadOutcome.FromUnfinishedWrite)
                Debug.LogWarning($"CubeHaul: the saved settings could not be read ({store.LastProblem ?? "missing"}); " +
                                 (o == ProgressLoadOutcome.FromBackup ? "the backup is used." : o == ProgressLoadOutcome.FromUnfinishedWrite ? "the file that was being written is used." : "the defaults are used."), this);
            return current;
        }
    }
}
