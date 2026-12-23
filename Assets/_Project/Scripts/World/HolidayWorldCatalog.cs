using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    [CreateAssetMenu(menuName = "Holiday Run/World Catalog", fileName = "WorldCatalog")]
    public sealed class HolidayWorldCatalog : ScriptableObject
    {
        public List<WorldDefinition> worlds = new List<WorldDefinition>();

        public WorldDefinition Find(string id)
        {
            return worlds.Find(world => world != null &&
                string.Equals(world.worldId, id, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
