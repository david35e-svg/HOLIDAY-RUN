using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    public sealed class TrackSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private TrackSegment[] segmentPrefabs;
        [SerializeField, Min(1)] private int segmentsAhead = 5;
        [SerializeField, Min(1)] private int segmentsBehind = 1;

        private readonly Queue<TrackSegment> activeSegments = new Queue<TrackSegment>();
        private float nextSpawnZ;
        private float segmentLength = 30f;

        private void Start()
        {
            if (segmentPrefabs == null || segmentPrefabs.Length == 0)
            {
                Debug.LogWarning("TrackSpawner: assign at least one segment prefab.", this);
                enabled = false;
                return;
            }

            segmentLength = segmentPrefabs[0].Length;
            for (int i = 0; i < segmentsAhead + segmentsBehind; i++) SpawnSegment();
        }

        private void Update()
        {
            if (player == null || segmentPrefabs == null || segmentPrefabs.Length == 0) return;

            while (nextSpawnZ < player.position.z + segmentsAhead * segmentLength)
                SpawnSegment();

            while (activeSegments.Count > segmentsAhead + segmentsBehind)
            {
                TrackSegment oldest = activeSegments.Peek();
                if (oldest.transform.position.z + oldest.Length >= player.position.z - segmentLength)
                    break;

                activeSegments.Dequeue();
                Destroy(oldest.gameObject);
            }
        }

        private void SpawnSegment()
        {
            TrackSegment prefab = segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
            TrackSegment segment = Instantiate(prefab, new Vector3(0f, 0f, nextSpawnZ), Quaternion.identity, transform);
            activeSegments.Enqueue(segment);
            nextSpawnZ += segment.Length;
        }
    }
}
