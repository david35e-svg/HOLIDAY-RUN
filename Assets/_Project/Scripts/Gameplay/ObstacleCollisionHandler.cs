using UnityEngine;

namespace HolidayRun
{
    public sealed class ObstacleCollisionHandler : MonoBehaviour
    {
        [SerializeField] private PowerUpController powerUps;

        public void HandleObstacleHit()
        {
            if (powerUps != null && powerUps.HasShield)
            {
                powerUps.ConsumeShield();
                return;
            }

            if (GameManager.Instance != null)
                GameManager.Instance.EndRun();
        }
    }
}
