using UnityEngine;

namespace HolidayRun
{
    public static class ObstaclePatternValidator
    {
        // Initial lane-only validation. Jump/slide timing validation must be added
        // when authored obstacle metadata is introduced.
        public static bool HasAtLeastOneOpenLane(bool[] blockedLanes)
        {
            if (blockedLanes == null || blockedLanes.Length != 3) return false;
            for (int i = 0; i < blockedLanes.Length; i++)
                if (!blockedLanes[i]) return true;
            return false;
        }
    }
}
