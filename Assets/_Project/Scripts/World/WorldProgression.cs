using System;
using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    public static class WorldProgression
    {
        private const string UnlockedKey = "holiday_run_unlocked_worlds_v1";

        public static HashSet<string> LoadUnlocked()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string raw = PlayerPrefs.GetString(UnlockedKey, "hanukkah");
            foreach (string id in raw.Split('|'))
                if (!string.IsNullOrWhiteSpace(id)) result.Add(id.Trim());
            result.Add("hanukkah");
            return result;
        }

        public static void Unlock(string worldId)
        {
            if (string.IsNullOrWhiteSpace(worldId)) return;
            var unlocked = LoadUnlocked();
            if (unlocked.Add(worldId))
            {
                PlayerPrefs.SetString(UnlockedKey, string.Join("|", unlocked));
                PlayerPrefs.Save();
            }
        }

        public static bool IsUnlocked(string worldId) => LoadUnlocked().Contains(worldId);
    }
}
