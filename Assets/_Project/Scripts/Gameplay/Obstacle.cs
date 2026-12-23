using UnityEngine;

namespace HolidayRun
{
    [RequireComponent(typeof(Collider))]
    public sealed class Obstacle : MonoBehaviour
    {
        private bool triggered;
        [SerializeField] private ObstacleCollisionHandler collisionHandler;

        private void OnTriggerEnter(Collider other)
        {
            if (triggered || !other.GetComponentInParent<PlayerRunnerController>()) return;
            triggered = true;

            if (collisionHandler != null) collisionHandler.HandleObstacleHit();
            else if (GameManager.Instance != null) GameManager.Instance.EndRun();
        }
    }
}
