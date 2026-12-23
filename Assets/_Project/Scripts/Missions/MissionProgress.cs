using System;
using UnityEngine;

namespace HolidayRun
{
    [Serializable]
    public sealed class MissionProgress
    {
        public string missionId;
        public int current;
        public bool claimed;
    }
}
