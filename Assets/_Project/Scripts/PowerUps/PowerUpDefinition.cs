using UnityEngine;

namespace HolidayRun
{
    [CreateAssetMenu(menuName = "Holiday Run/Power-Up Definition", fileName = "PowerUpDefinition")]
    public sealed class PowerUpDefinition : ScriptableObject
    {
        public PowerUpType type;
        public string displayNameHebrew;
        [Min(0.1f)] public float durationSeconds = 5f;
        public Sprite icon;
        public GameObject pickupPrefab;
    }
}
