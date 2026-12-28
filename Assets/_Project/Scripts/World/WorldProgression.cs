namespace HolidayRun
{
    public static class WorldProgression
    {
        public static bool IsUnlocked(PlayerSaveData save, string worldId) => save.unlockedWorlds.Contains(worldId);

        public static void Unlock(PlayerSaveData save, string worldId)
        {
            if (!IsUnlocked(save, worldId)) save.unlockedWorlds.Add(worldId);
        }
    }
}
