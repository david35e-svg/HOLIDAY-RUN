using UnityEngine;

namespace HolidayRun
{
    /// <summary>Distance, coins and score of the current run.</summary>
    public sealed class RunSession
    {
        public const int PointsPerCoin = 10;

        private float score;

        public int Coins { get; private set; }
        public float Distance { get; private set; }
        public int Score => Mathf.FloorToInt(score);

        public void AddDistance(float meters, int multiplier)
        {
            Distance += meters;
            score += meters * multiplier;
        }

        public void AddCoins(int amount, int multiplier)
        {
            Coins += amount;
            score += amount * PointsPerCoin * multiplier;
        }

        public void Reset()
        {
            Coins = 0;
            Distance = score = 0f;
        }
    }
}
