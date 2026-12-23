using UnityEngine;

namespace HolidayRun
{
    public sealed class RunScore : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField, Min(0f)] private float pointsPerMeter = 1f;

        public float Distance { get; private set; }
        public int Coins { get; private set; }
        public int Score => Mathf.FloorToInt(Distance * pointsPerMeter) + Coins * 10;

        private float startZ;

        private void Start()
        {
            if (player != null) startZ = player.position.z;
        }

        private void Update()
        {
            if (player == null) return;
            Distance = Mathf.Max(Distance, player.position.z - startZ);
        }

        public void AddCoin(int amount = 1)
        {
            Coins += Mathf.Max(0, amount);
        }

        public void ResetRun()
        {
            Distance = 0f;
            Coins = 0;
            if (player != null) startZ = player.position.z;
        }
    }
}
