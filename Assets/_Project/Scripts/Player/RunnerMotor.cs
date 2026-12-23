using UnityEngine;

namespace HolidayRun
{
    // Shared movement API used by gameplay systems and UI input adapters.
    // PlayerRunnerController remains the initial prototype implementation.
    public sealed class RunnerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerRunnerController runner;

        private void Reset() => runner = GetComponent<PlayerRunnerController>();

        public void LaneLeft() { if (runner != null) runner.MoveLeft(); }
        public void LaneRight() { if (runner != null) runner.MoveRight(); }
        public void TryJump() { if (runner != null) runner.Jump(); }
        public void TrySlide() { if (runner != null) runner.Slide(); }
    }
}
