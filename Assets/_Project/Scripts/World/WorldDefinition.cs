using UnityEngine;

namespace HolidayRun
{
    [CreateAssetMenu(menuName = "Holiday Run/World Definition", fileName = "WorldDefinition")]
    public sealed class WorldDefinition : ScriptableObject
    {
        public string worldId = "hanukkah";
        public string displayNameHebrew = "חנוכה";
        [TextArea] public string descriptionHebrew;
        public GameObject environmentPrefab;
        public GameObject[] obstaclePrefabs;
        public GameObject[] collectiblePrefabs;
        public AudioClip backgroundMusic;
        public bool unlockedByDefault;
    }
}
