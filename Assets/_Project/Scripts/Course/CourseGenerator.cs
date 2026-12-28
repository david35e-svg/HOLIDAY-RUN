using System;
using System.Collections.Generic;

namespace HolidayRun
{
    /// <summary>
    /// Builds the course from hand-written patterns, never from pure randomness.
    /// Letters are lanes, left to right: '.' open, 'L' jump, 'H' slide, 'X' change lane.
    /// </summary>
    public sealed class CourseGenerator
    {
        public const float FirstRowZ = 35f;
        // Time between rows. The slowest manoeuvre (jump, or crossing two lanes) must fit inside it.
        public const float EasyRowSeconds = 1.35f;
        public const float HardRowSeconds = 1.0f;

        private sealed class Pattern
        {
            public readonly float MinDifficulty;
            public readonly string[] Rows;
            public Pattern(float minDifficulty, params string[] rows)
            {
                MinDifficulty = minDifficulty;
                Rows = rows;
            }
        }

        private static readonly Pattern[] Patterns =
        {
            new Pattern(0f, ".X."),
            new Pattern(0f, "X.."),
            new Pattern(0f, "..X"),
            new Pattern(0f, ".L."),
            new Pattern(0f, "LLL"),
            new Pattern(0.08f, "HHH"),
            new Pattern(0.08f, "X.X"),
            new Pattern(0.08f, "XX."),
            new Pattern(0.08f, ".XX"),
            new Pattern(0.15f, "XLX"),
            new Pattern(0.15f, "LXH"),
            new Pattern(0.15f, "HXL"),
            new Pattern(0.25f, "XHX"),
            new Pattern(0.25f, "LLL", "HHH"),
            new Pattern(0.25f, "XX.", ".XX"),
            new Pattern(0.25f, ".XX", "XX."),
            new Pattern(0.4f, "HHH", "LLL", "X.X"),
            new Pattern(0.4f, "XXL", "LXX"),
            new Pattern(0.6f, "XLX", "XHX", "LXX"),
            new Pattern(0.6f, "HXX", "XXH", "LLL"),
        };

        private readonly Queue<string> pending = new Queue<string>();
        private readonly List<Pattern> candidates = new List<Pattern>();
        private Random random;
        private float nextZ;
        private int rowsUntilPowerUp;

        public CourseGenerator(int seed) => Reset(seed);

        public float NextZ => nextZ;

        public void Reset(int seed)
        {
            random = new Random(seed);
            pending.Clear();
            nextZ = FirstRowZ;
            rowsUntilPowerUp = 8;
        }

        /// <param name="speed">Running speed, so that spacing is measured in reaction time.</param>
        /// <param name="difficulty">0 at the start of a run, 1 at top speed.</param>
        public CourseRow Next(float speed, float difficulty)
        {
            if (pending.Count == 0) QueuePattern(difficulty);
            string cells = pending.Dequeue();

            float seconds = EasyRowSeconds + (HardRowSeconds - EasyRowSeconds) * difficulty;
            float gap = speed * seconds;
            var row = new CourseRow
            {
                Z = nextZ,
                Left = Parse(cells[0]),
                Center = Parse(cells[1]),
                Right = Parse(cells[2]),
            };
            row.GuideLane = PickSurvivableLane(row);

            if (--rowsUntilPowerUp <= 0)
            {
                rowsUntilPowerUp = random.Next(12, 19);
                row.HasPowerUp = true;
                row.PowerUp = (PowerUpType)random.Next(0, 4);
                row.PowerUpZ = nextZ + gap * 0.5f;
            }

            nextZ += gap;
            return row;
        }

        private void QueuePattern(float difficulty)
        {
            candidates.Clear();
            foreach (Pattern pattern in Patterns)
                if (pattern.MinDifficulty <= difficulty) candidates.Add(pattern);
            foreach (string row in candidates[random.Next(candidates.Count)].Rows) pending.Enqueue(row);
        }

        private int PickSurvivableLane(CourseRow row)
        {
            int first = random.Next(0, 3);
            for (int i = 0; i < 3; i++)
            {
                int lane = (first + i) % 3;
                if (row[lane] != ObstacleKind.Full) return lane;
            }
            throw new InvalidOperationException("Obstacle pattern blocks all three lanes.");
        }

        private static ObstacleKind Parse(char cell)
        {
            switch (cell)
            {
                case '.': return ObstacleKind.None;
                case 'L': return ObstacleKind.Low;
                case 'H': return ObstacleKind.High;
                case 'X': return ObstacleKind.Full;
                default: throw new ArgumentException("Unknown obstacle letter: " + cell);
            }
        }
    }
}
