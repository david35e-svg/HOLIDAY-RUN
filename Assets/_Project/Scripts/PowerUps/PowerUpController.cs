using System;
using System.Collections;
using UnityEngine;

namespace HolidayRun
{
    public sealed class PowerUpController : MonoBehaviour
    {
        public event Action<PowerUpType, float> PowerUpStarted;
        public event Action<PowerUpType> PowerUpEnded;

        public bool HasShield { get; private set; }
        public bool HasCoinMagnet { get; private set; }

        public bool ConsumeShield()
        {
            if (!HasShield) return false;
            HasShield = false;
            PowerUpEnded?.Invoke(PowerUpType.Shield);
            return true;
        }
        public float SpeedMultiplier { get; private set; } = 1f;
        public float ScoreMultiplier { get; private set; } = 1f;

        private Coroutine activeRoutine;

        public void Activate(PowerUpDefinition definition)
        {
            if (definition == null) return;
            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(RunPowerUp(definition.type, definition.durationSeconds));
        }

        private IEnumerator RunPowerUp(PowerUpType type, float duration)
        {
            Apply(type, true);
            PowerUpStarted?.Invoke(type, duration);
            yield return new WaitForSeconds(duration);
            Apply(type, false);
            PowerUpEnded?.Invoke(type);
            activeRoutine = null;
        }

        private void Apply(PowerUpType type, bool enabledState)
        {
            switch (type)
            {
                case PowerUpType.Shield:
                    HasShield = enabledState;
                    break;
                case PowerUpType.CoinMagnet:
                    HasCoinMagnet = enabledState;
                    break;
                case PowerUpType.SpeedBoost:
                    SpeedMultiplier = enabledState ? 1.5f : 1f;
                    break;
                case PowerUpType.ScoreMultiplier:
                    ScoreMultiplier = enabledState ? 2f : 1f;
                    break;
            }
        }

        private void OnDisable()
        {
            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = null;
            HasShield = false;
            HasCoinMagnet = false;
            SpeedMultiplier = 1f;
            ScoreMultiplier = 1f;
        }
    }
}
