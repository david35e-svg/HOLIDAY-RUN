using UnityEngine;
using UnityEngine.InputSystem;

namespace HolidayRun
{
    /// <summary>Turns swipes and keyboard keys into runner commands.</summary>
    public sealed class RunnerInput
    {
        private const float SwipeInches = 0.22f;
        private const float FallbackDpi = 160f;

        private Vector2 start;
        private bool tracking;

        public void Reset() => tracking = false;

        public void Read(RunnerMotion motion)
        {
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame) motion.MoveLeft();
                if (keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame) motion.MoveRight();
                if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame) motion.Jump();
                if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) motion.Slide();
            }

            // Pointer covers both a finger and a mouse drag.
            Pointer pointer = Pointer.current;
            if (pointer == null) return;
            Vector2 position = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame)
            {
                start = position;
                tracking = true;
                return;
            }
            if (!pointer.press.isPressed) tracking = false;
            if (!tracking) return;

            // Fires as soon as the finger has moved far enough, without waiting for release.
            Vector2 delta = position - start;
            float dpi = Screen.dpi > 0f ? Screen.dpi : FallbackDpi;
            if (delta.magnitude < SwipeInches * dpi) return;
            tracking = false;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                if (delta.x < 0f) motion.MoveLeft(); else motion.MoveRight();
            }
            else if (delta.y < 0f) motion.Slide();
            else motion.Jump();
        }
    }
}
