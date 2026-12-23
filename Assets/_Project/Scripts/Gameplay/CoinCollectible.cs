using UnityEngine;

namespace HolidayRun
{
    [RequireComponent(typeof(Collider))]
    public sealed class CoinCollectible : MonoBehaviour
    {
        [SerializeField, Min(1)] private int value = 1;
        [SerializeField] private AudioSource pickupAudio;

        private bool collected;
        private Transform attractionTarget;
        private float attractionSpeed;

        public void AttractTo(Transform target, float speed)
        {
            if (collected || target == null) return;
            attractionTarget = target;
            attractionSpeed = Mathf.Max(0.1f, speed);
        }

        private void Update()
        {
            if (attractionTarget == null || collected) return;
            transform.position = Vector3.MoveTowards(transform.position, attractionTarget.position, attractionSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.GetComponentInParent<PlayerRunnerController>()) return;
            collected = true;

            RunSession session = FindFirstObjectByType<RunSession>();
            if (session != null) session.AddCoins(value);
            else
            {
                RunScore score = FindFirstObjectByType<RunScore>();
                if (score != null) score.AddCoin(value);
            }

            if (pickupAudio != null)
                AudioSource.PlayClipAtPoint(pickupAudio.clip, transform.position);

            Destroy(gameObject);
        }
    }
}
