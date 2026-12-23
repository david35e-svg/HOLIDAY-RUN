using UnityEngine;

namespace HolidayRun
{
    public sealed class TrackSegment : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float length = 30f;
        public float Length => length;

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
    }
}
