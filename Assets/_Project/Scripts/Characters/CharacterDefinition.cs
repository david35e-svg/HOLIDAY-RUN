using UnityEngine;

namespace HolidayRun
{
    [CreateAssetMenu(menuName = "Holiday Run/Character Definition", fileName = "CharacterDefinition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        public string characterId = "starter";
        public string displayNameHebrew = "הדמות הראשונה";
        public GameObject characterPrefab;
        public Sprite portrait;
        [TextArea] public string descriptionHebrew;
        public int unlockCost;
        public bool unlockedByDefault = true;
    }
}
