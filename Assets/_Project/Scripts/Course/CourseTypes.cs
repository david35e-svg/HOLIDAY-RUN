namespace HolidayRun
{
    public enum ObstacleKind
    {
        None,
        Low,   // jump over
        High,  // slide under
        Full   // change lane
    }

    /// <summary>One line of obstacles across the three lanes.</summary>
    public struct CourseRow
    {
        public float Z;
        public ObstacleKind Left;
        public ObstacleKind Center;
        public ObstacleKind Right;
        /// <summary>A lane that can be survived; the coins lead the player to it.</summary>
        public int GuideLane;
        public bool HasPowerUp;
        public PowerUpType PowerUp;
        public float PowerUpZ;

        public ObstacleKind this[int lane] => lane == 0 ? Left : lane == 1 ? Center : Right;
    }
}
