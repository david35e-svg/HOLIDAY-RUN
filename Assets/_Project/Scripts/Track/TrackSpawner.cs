using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    /// <summary>Keeps the street going by moving passed segments back to the front.</summary>
    public sealed class TrackSpawner : MonoBehaviour
    {
        [SerializeField] private TrackSegment[] segmentPrefabs;
        [SerializeField, Min(3)] private int segmentCount = 6;

        private readonly Queue<TrackSegment> segments = new Queue<TrackSegment>();
        private float nextZ;

        private void Awake()
        {
            for (int i = 0; i < segmentCount; i++)
                segments.Enqueue(Instantiate(segmentPrefabs[i % segmentPrefabs.Length], transform));
            ResetTrack();
        }

        public void ResetTrack()
        {
            nextZ = -segments.Peek().Length;
            for (int i = 0; i < segments.Count; i++) MoveOldestToFront();
        }

        public void Advance(float runnerZ)
        {
            while (segments.Peek().transform.position.z + segments.Peek().Length < runnerZ - 10f)
                MoveOldestToFront();
        }

        private void MoveOldestToFront()
        {
            TrackSegment segment = segments.Dequeue();
            segment.SetPosition(new Vector3(0f, 0f, nextZ));
            nextZ += segment.Length;
            segments.Enqueue(segment);
        }
    }
}
