using UnityEngine;

namespace HolidayRun
{
    [CreateAssetMenu(menuName = "Holiday Run/Obstacle Pattern", fileName = "ObstaclePattern")]
    public sealed class ObstaclePatternDefinition : ScriptableObject
    {
        [Tooltip("A pattern should leave at least one lane/action route survivable.")]
        public string patternId;
        public GameObject[] obstaclePrefabs;
        [Range(0f, 1f)] public float difficultyWeight = 0.5f;
        public float minimumRunSpeed = 0f;
    }
}
