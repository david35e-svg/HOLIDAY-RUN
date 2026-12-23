using UnityEngine;

namespace HolidayRun
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);
        [SerializeField, Min(0.01f)] private float smoothTime = 0.12f;
        [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.5f, 5f);

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.position + target.rotation * offset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
            transform.LookAt(target.position + target.rotation * lookOffset);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
