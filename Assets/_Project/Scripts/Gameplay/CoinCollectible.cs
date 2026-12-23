using UnityEngine;

namespace HolidayRun
{
    [RequireComponent(typeof(Collider))]
    public sealed class CoinCollectible : MonoBehaviour
    {
        [SerializeField, Min(1)] private int value = 1;
        [SerializeField] private AudioSource pickupAudio;

        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.GetComponentInParent<PlayerRunnerController>()) return;
            collected = true;

            RunScore score = FindFirstObjectByType<RunScore>();
            if (score != null) score.AddCoin(value);

            if (pickupAudio != null)
                AudioSource.PlayClipAtPoint(pickupAudio.clip, transform.position);

            Destroy(gameObject);
        }
    }
}
