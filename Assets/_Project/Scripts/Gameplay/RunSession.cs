using System;
using UnityEngine;

namespace HolidayRun
{
    public sealed class RunSession : MonoBehaviour
    {
        public event Action<int> CoinCountChanged;
        public event Action<int> ScoreChanged;

        [SerializeField] private Transform player;
        [SerializeField] private float pointsPerMeter = 1f;

        public int Coins { get; private set; }
        public int Score { get; private set; }
        public float Distance { get; private set; }
        private float startZ;
        private int lastPublishedScore = -1;

        private void Start()
        {
            if (player != null) startZ = player.position.z;
        }

        private void Update()
        {
            if (player == null || (GameManager.Instance != null &&
                GameManager.Instance.State != GameState.Playing)) return;

            Distance = Mathf.Max(0f, player.position.z - startZ);
            int nextScore = Mathf.FloorToInt(Distance * pointsPerMeter) + Coins * 10;
            if (nextScore == lastPublishedScore) return;
            Score = nextScore;
            lastPublishedScore = nextScore;
            ScoreChanged?.Invoke(Score);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            CoinCountChanged?.Invoke(Coins);
            lastPublishedScore = -1;
        }

        public void ResetSession()
        {
            Coins = 0;
            Score = 0;
            Distance = 0f;
            if (player != null) startZ = player.position.z;
            lastPublishedScore = -1;
            CoinCountChanged?.Invoke(Coins);
            ScoreChanged?.Invoke(Score);
        }
    }
}
