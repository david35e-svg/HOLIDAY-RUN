using UnityEngine;

namespace HolidayRun
{
    public sealed class CollectibleMagnet : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField, Min(0.1f)] private float attractionRadius = 5f;
        [SerializeField, Min(0.1f)] private float attractionSpeed = 12f;

        private void Update()
        {
            if (player == null) return;
            Collider[] hits = Physics.OverlapSphere(player.position, attractionRadius);
            foreach (Collider hit in hits)
            {
                CoinCollectible coin = hit.GetComponent<CoinCollectible>();
                if (coin != null) coin.AttractTo(player, attractionSpeed);
            }
        }
    }
}
