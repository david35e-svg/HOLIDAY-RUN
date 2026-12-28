using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HolidayRun
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = LocalSaveService.CurrentVersion;
        public int coins;
        public int bestScore;
        public string selectedCharacterId = "starter";
        public List<string> unlockedWorlds = new List<string> { "hanukkah" };
    }

    /// <summary>JSON save file with a backup copy, so a crash during saving never loses progress.</summary>
    public static class LocalSaveService
    {
        public const int CurrentVersion = 1;

        /// <summary>Tests point this at a temporary folder.</summary>
        public static string Folder { get; set; }

        private static string MainPath => Path.Combine(Folder ?? Application.persistentDataPath, "save.json");
        private static string BackupPath => MainPath + ".bak";

        public static PlayerSaveData Load() => TryRead(MainPath) ?? TryRead(BackupPath) ?? new PlayerSaveData();

        public static void Save(PlayerSaveData data)
        {
            data.schemaVersion = CurrentVersion;
            string temporary = MainPath + ".tmp";
            try
            {
                File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
                // Only a readable save may become the backup.
                if (TryRead(MainPath) != null) File.Copy(MainPath, BackupPath, true);
                File.Copy(temporary, MainPath, true);
                File.Delete(temporary);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogError("Progress could not be saved: " + exception.Message);
            }
        }

        private static PlayerSaveData TryRead(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(path));
                return data != null && data.schemaVersion > 0 ? data : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Save file is unreadable: " + path + ". " + exception.Message);
                return null;
            }
        }
    }
}
