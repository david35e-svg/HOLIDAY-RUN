using UnityEngine;

namespace HolidayRun
{
    /// <summary>
    /// Lane, jump and slide movement as plain code, without physics or scene objects,
    /// so it behaves the same at any frame rate and can be tested directly.
    /// </summary>
    public sealed class RunnerMotion
    {
        public const int LaneCount = 3;
        public const float LaneWidth = 2.5f;
        public const float LaneChangeSpeed = 14f;
        public const float JumpHeight = 1.7f;
        public const float Gravity = 32f;
        public const float SlideDuration = 0.7f;
        public const float StandingHeight = 1.8f;
        public const float SlidingHeight = 0.9f;
        private const float FastFallSpeed = 18f;
        // A swipe made slightly before landing still counts.
        private const float JumpBuffer = 0.15f;

        public int Lane { get; private set; } = 1;
        public float X { get; private set; }
        public float Y { get; private set; }
        public bool Grounded { get; private set; } = true;
        public bool IsSliding => slideTimer > 0f;
        public float Height => IsSliding ? SlidingHeight : StandingHeight;

        private float verticalSpeed;
        private float slideTimer;
        private float jumpBuffer;
        private bool slideOnLanding;

        public static float LaneX(int lane) => (lane - 1) * LaneWidth;

        public void Reset()
        {
            Lane = 1;
            X = Y = verticalSpeed = slideTimer = jumpBuffer = 0f;
            Grounded = true;
            slideOnLanding = false;
        }

        public void MoveLeft() => Lane = Mathf.Max(0, Lane - 1);
        public void MoveRight() => Lane = Mathf.Min(LaneCount - 1, Lane + 1);

        public void Jump()
        {
            if (!Grounded)
            {
                jumpBuffer = JumpBuffer;
                return;
            }
            slideTimer = 0f;
            slideOnLanding = false;
            Grounded = false;
            verticalSpeed = Mathf.Sqrt(2f * JumpHeight * Gravity);
        }

        public void Slide()
        {
            if (Grounded)
            {
                slideTimer = SlideDuration;
                return;
            }
            // Swiping down in the air drops quickly and rolls into a slide.
            verticalSpeed = Mathf.Min(verticalSpeed, -FastFallSpeed);
            slideOnLanding = true;
            jumpBuffer = 0f;
        }

        public void Step(float dt)
        {
            X = Mathf.MoveTowards(X, LaneX(Lane), LaneChangeSpeed * dt);
            slideTimer = Mathf.Max(0f, slideTimer - dt);
            if (Grounded) return;

            jumpBuffer = Mathf.Max(0f, jumpBuffer - dt);
            Y += verticalSpeed * dt - 0.5f * Gravity * dt * dt;
            verticalSpeed -= Gravity * dt;
            if (Y > 0f) return;

            Y = 0f;
            verticalSpeed = 0f;
            Grounded = true;
            if (slideOnLanding)
            {
                slideOnLanding = false;
                Slide();
            }
            else if (jumpBuffer > 0f)
            {
                jumpBuffer = 0f;
                Jump();
            }
        }
    }
}
