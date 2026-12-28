using UnityEngine;

namespace HolidayRun
{
    /// <summary>Hit boxes. Slightly smaller than the visuals, so near misses are forgiven.</summary>
    public static class CourseCollision
    {
        public const float LowTop = 0.8f;
        public const float HighBottom = 1.15f;
        public const float HalfDepth = 0.65f; // obstacle and runner together
        private const float HalfWidth = 1.15f; // obstacle and runner together

        public static bool Hits(CourseRow row, RunnerMotion runner, float runnerZ)
        {
            if (Mathf.Abs(row.Z - runnerZ) > HalfDepth) return false;
            for (int lane = 0; lane < RunnerMotion.LaneCount; lane++)
            {
                if (row[lane] == ObstacleKind.None) continue;
                if (Mathf.Abs(RunnerMotion.LaneX(lane) - runner.X) > HalfWidth) continue;
                if (Blocks(row[lane], runner)) return true;
            }
            return false;
        }

        private static bool Blocks(ObstacleKind kind, RunnerMotion runner)
        {
            switch (kind)
            {
                case ObstacleKind.Low: return runner.Y < LowTop;
                case ObstacleKind.High: return runner.Y + runner.Height > HighBottom;
                default: return true;
            }
        }
    }
}
