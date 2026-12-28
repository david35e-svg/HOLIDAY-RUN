using UnityEngine;

namespace HolidayRun
{
    public static class RunSpeed
    {
        public const float Start = 9f;
        public const float Top = 19f;
        public const float SecondsToTop = 120f;

        public static float Difficulty(float elapsed) => Mathf.Clamp01(elapsed / SecondsToTop);
        public static float At(float elapsed) => Mathf.Lerp(Start, Top, Difficulty(elapsed));
    }
}
