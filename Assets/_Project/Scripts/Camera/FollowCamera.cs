using UnityEngine;

namespace HolidayRun
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.3f, -6.2f);
        [SerializeField] private float pitch = 17f;
        [SerializeField, Range(0f, 1f)] private float sideFollow = 0.75f;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.12f;

        private float x;
        private float velocity;

        // Only the sideways movement is smoothed: smoothing the forward axis makes a runner jitter.
        private void LateUpdate()
        {
            x = Mathf.SmoothDamp(x, target.position.x * sideFollow, ref velocity, smoothTime);
            transform.SetPositionAndRotation(
                new Vector3(x + offset.x, offset.y, target.position.z + offset.z),
                Quaternion.Euler(pitch, 0f, 0f));
        }
    }
}
