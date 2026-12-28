using System.Collections.Generic;

namespace HolidayRun
{
    /// <summary>Plays the course by itself. Used to prove that generated courses can be survived.</summary>
    public static class AutoPilot
    {
        private const float ActionLeadSeconds = 0.3f;

        public static void Drive(RunnerMotion runner, float runnerZ, float speed, IReadOnlyList<CourseRow> rows)
        {
            foreach (CourseRow row in rows)
            {
                if (row.Z + CourseCollision.HalfDepth < runnerZ) continue;

                int target = row.GuideLane;
                if (runner.Lane > target) runner.MoveLeft();
                else if (runner.Lane < target) runner.MoveRight();

                float seconds = (row.Z - runnerZ) / speed;
                if (seconds > 0f && seconds <= ActionLeadSeconds)
                {
                    if (row[target] == ObstacleKind.Low && runner.Grounded) runner.Jump();
                    if (row[target] == ObstacleKind.High && !runner.IsSliding) runner.Slide();
                }
                return;
            }
        }
    }
}
