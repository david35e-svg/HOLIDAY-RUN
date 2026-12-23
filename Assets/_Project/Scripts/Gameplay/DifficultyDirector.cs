using UnityEngine;

namespace HolidayRun
{
    public sealed class DifficultyDirector : MonoBehaviour
    {
        [SerializeField] private PlayerRunnerController runner;
        [SerializeField] private float initialSpeed = 8f;
        [SerializeField] private float speedIncreasePerMinute = 0.8f;
        [SerializeField] private float maximumSpeed = 16f;

        private float elapsed;

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            elapsed += Time.deltaTime;
            if (runner != null)
                runner.SetForwardSpeed(Mathf.Min(maximumSpeed, initialSpeed + elapsed / 60f * speedIncreasePerMinute));
        }

        public void ResetDifficulty()
        {
            elapsed = 0f;
            if (runner != null) runner.SetForwardSpeed(initialSpeed);
        }
    }
}
