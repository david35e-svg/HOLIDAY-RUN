using System;
using System.Text;

namespace HolidayRun
{
    /// <summary>
    /// Unity's Text component draws characters strictly left to right. This reorders one
    /// line of Hebrew for it, while keeping numbers and Latin words readable.
    /// </summary>
    public static class HebrewText
    {
        public static string Visual(string text)
        {
            char[] chars = text.ToCharArray();
            Array.Reverse(chars);
            var result = new StringBuilder(chars.Length);
            int i = 0;
            while (i < chars.Length)
            {
                if (!IsLeftToRight(chars[i]))
                {
                    result.Append(Mirror(chars[i++]));
                    continue;
                }
                int end = i;
                while (end < chars.Length && (IsLeftToRight(chars[end]) ||
                       (IsJoiner(chars[end]) && end + 1 < chars.Length && IsLeftToRight(chars[end + 1])))) end++;
                for (int k = end - 1; k >= i; k--) result.Append(chars[k]);
                i = end;
            }
            return result.ToString();
        }

        private static bool IsLeftToRight(char c) =>
            (c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        // Characters that stay inside a number or a Latin phrase: 1,250  3.5  HOLIDAY RUN
        private static bool IsJoiner(char c) => c == ',' || c == '.' || c == ':' || c == '/' || c == ' ';

        private static char Mirror(char c)
        {
            switch (c)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                default: return c;
            }
        }
    }
}
