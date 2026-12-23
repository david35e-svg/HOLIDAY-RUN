using UnityEngine;

namespace HolidayRun
{
    public enum MissionMetric { Distance, CoinsCollected, RunsCompleted, ScoreReached }

    [CreateAssetMenu(menuName = "Holiday Run/Mission", fileName = "Mission")]
    public sealed class MissionDefinition : ScriptableObject
    {
        public string missionId;
        public string titleHebrew;
        [TextArea] public string descriptionHebrew;
        public MissionMetric metric;
        [Min(1)] public int target = 100;
        [Min(0)] public int coinReward = 25;
    }
}
