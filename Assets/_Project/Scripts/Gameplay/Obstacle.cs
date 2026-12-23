using UnityEngine;

namespace HolidayRun
{
    [RequireComponent(typeof(Collider))]
    public sealed class Obstacle : MonoBehaviour
    {
        private bool triggered;

        private void OnTriggerEnter(Collider other)
        {
            if (triggered || !other.GetComponentInParent<PlayerRunnerController>()) return;
            triggered = true;

            if (GameManager.Instance != null)
                GameManager.Instance.EndRun();
        }
    }
}
