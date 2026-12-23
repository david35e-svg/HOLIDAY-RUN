using System;
using UnityEngine;

namespace HolidayRun
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int schemaVersion = 1;
        public int coins;
        public int bestScore;
        public string selectedCharacterId = "starter";
    }

    public static class LocalSaveService
    {
        private const string SaveKey = "holiday_run_player_save_v1";

        public static PlayerSaveData Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return new PlayerSaveData();

            try
            {
                string json = PlayerPrefs.GetString(SaveKey);
                PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
                return data ?? new PlayerSaveData();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Save could not be loaded. Starting with default data. " + exception.Message);
                return new PlayerSaveData();
            }
        }

        public static void Save(PlayerSaveData data)
        {
            if (data == null) return;
            data.schemaVersion = 1;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(SaveKey);
        }
    }
}
