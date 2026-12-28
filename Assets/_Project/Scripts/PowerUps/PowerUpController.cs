using UnityEngine;

namespace HolidayRun
{
    /// <summary>Independent timer per power-up, so several can run at the same time.</summary>
    public sealed class PowerUpController
    {
        public const int TypeCount = 4;
        private static readonly float[] Durations = { 15f, 8f, 4f, 10f }; // PowerUpType order

        private readonly float[] remaining = new float[TypeCount];

        public float SpeedMultiplier => IsActive(PowerUpType.SpeedBoost) ? 1.5f : 1f;
        public int ScoreMultiplier => IsActive(PowerUpType.ScoreMultiplier) ? 2 : 1;

        public bool IsActive(PowerUpType type) => remaining[(int)type] > 0f;
        public float Fraction(PowerUpType type) => remaining[(int)type] / Durations[(int)type];
        public void Activate(PowerUpType type) => remaining[(int)type] = Durations[(int)type];

        public bool ConsumeShield()
        {
            if (!IsActive(PowerUpType.Shield)) return false;
            remaining[(int)PowerUpType.Shield] = 0f;
            return true;
        }

        public void Tick(float dt)
        {
            for (int i = 0; i < TypeCount; i++) remaining[i] = Mathf.Max(0f, remaining[i] - dt);
        }

        public void Reset()
        {
            for (int i = 0; i < TypeCount; i++) remaining[i] = 0f;
        }
    }
}
