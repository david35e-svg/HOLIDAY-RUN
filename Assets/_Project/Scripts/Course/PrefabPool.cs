using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    /// <summary>Reuses instances of one prefab instead of creating and destroying them.</summary>
    public sealed class PrefabPool
    {
        private readonly GameObject prefab;
        private readonly Transform parent;
        private readonly Stack<GameObject> free = new Stack<GameObject>();

        public PrefabPool(GameObject prefab, Transform parent)
        {
            this.prefab = prefab;
            this.parent = parent;
        }

        public GameObject Take(Vector3 position)
        {
            GameObject item = free.Count > 0 ? free.Pop() : Object.Instantiate(prefab, parent);
            item.transform.position = position;
            item.SetActive(true);
            return item;
        }

        public void Return(GameObject item)
        {
            item.SetActive(false);
            free.Push(item);
        }
    }
}
