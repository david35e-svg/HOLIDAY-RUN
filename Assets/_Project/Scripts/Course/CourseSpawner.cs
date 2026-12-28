using System.Collections.Generic;
using UnityEngine;

namespace HolidayRun
{
    /// <summary>Shows the generated course: obstacles, coins and power-ups.</summary>
    public sealed class CourseSpawner : MonoBehaviour
    {
        private const float ViewDistance = 110f;
        private const float RecycleDistance = 10f;
        private const float PickupRadius = 1.1f;
        private const float MagnetRadius = 9f;
        private const float MagnetSpeed = 45f;
        private const int CoinsPerRow = 5;
        private const float CoinSpacing = 1.6f;

        [SerializeField] private GameObject lowPrefab;
        [SerializeField] private GameObject highPrefab;
        [SerializeField] private GameObject fullPrefab;
        [SerializeField] private GameObject coinPrefab;
        [Tooltip("In PowerUpType order.")]
        [SerializeField] private GameObject[] powerUpPrefabs;

        private struct Item
        {
            public GameObject Object;
            public PrefabPool Pool;
            public PowerUpType PowerUp;
        }

        private readonly List<CourseRow> rows = new List<CourseRow>();
        private readonly List<Item> obstacles = new List<Item>();
        private readonly List<Item> coins = new List<Item>();
        private readonly List<Item> powerUps = new List<Item>();
        private CourseGenerator generator;
        private PrefabPool lowPool, highPool, fullPool, coinPool;
        private PrefabPool[] powerUpPools;

        public IReadOnlyList<CourseRow> Rows => rows;

        private void Awake()
        {
            lowPool = new PrefabPool(lowPrefab, transform);
            highPool = new PrefabPool(highPrefab, transform);
            fullPool = new PrefabPool(fullPrefab, transform);
            coinPool = new PrefabPool(coinPrefab, transform);
            powerUpPools = new PrefabPool[powerUpPrefabs.Length];
            for (int i = 0; i < powerUpPools.Length; i++)
                powerUpPools[i] = new PrefabPool(powerUpPrefabs[i], transform);
        }

        public void ResetCourse(int seed)
        {
            rows.Clear();
            Clear(obstacles, float.PositiveInfinity);
            Clear(coins, float.PositiveInfinity);
            Clear(powerUps, float.PositiveInfinity);
            if (generator == null) generator = new CourseGenerator(seed);
            else generator.Reset(seed);
        }

        public void Advance(float runnerZ, float speed, float difficulty)
        {
            while (generator.NextZ < runnerZ + ViewDistance) Spawn(generator.Next(speed, difficulty));

            float limit = runnerZ - RecycleDistance;
            while (rows.Count > 0 && rows[0].Z < limit) rows.RemoveAt(0);
            Clear(obstacles, limit);
            Clear(coins, limit);
            Clear(powerUps, limit);
        }

        public bool Hits(RunnerMotion runner, float runnerZ)
        {
            foreach (CourseRow row in rows)
                if (CourseCollision.Hits(row, runner, runnerZ)) return true;
            return false;
        }

        public int CollectCoins(Vector3 runnerCenter, bool magnet, float dt)
        {
            int collected = 0;
            for (int i = coins.Count - 1; i >= 0; i--)
            {
                Transform coin = coins[i].Object.transform;
                float distance = Vector3.Distance(coin.position, runnerCenter);
                if (magnet && distance < MagnetRadius)
                {
                    coin.position = Vector3.MoveTowards(coin.position, runnerCenter, MagnetSpeed * dt);
                    distance = Vector3.Distance(coin.position, runnerCenter);
                }
                if (distance > PickupRadius) continue;
                Recycle(coins, i);
                collected++;
            }
            return collected;
        }

        public bool TryTakePowerUp(Vector3 runnerCenter, out PowerUpType type)
        {
            for (int i = powerUps.Count - 1; i >= 0; i--)
            {
                if (Vector3.Distance(powerUps[i].Object.transform.position, runnerCenter) > PickupRadius + 0.3f) continue;
                type = powerUps[i].PowerUp;
                Recycle(powerUps, i);
                return true;
            }
            type = default;
            return false;
        }

        private void Spawn(CourseRow row)
        {
            rows.Add(row);
            for (int lane = 0; lane < RunnerMotion.LaneCount; lane++)
            {
                PrefabPool pool = PoolFor(row[lane]);
                if (pool != null) Add(obstacles, pool, new Vector3(RunnerMotion.LaneX(lane), 0f, row.Z), default);
            }

            bool jump = row[row.GuideLane] == ObstacleKind.Low;
            for (int i = 0; i < CoinsPerRow; i++)
            {
                float offset = (i - CoinsPerRow / 2) * CoinSpacing;
                float height = 0.8f;
                if (jump) height += 1.4f * (1f - Mathf.Pow(offset / (CoinSpacing * 3f), 2f)); // arc over the obstacle
                Add(coins, coinPool, new Vector3(RunnerMotion.LaneX(row.GuideLane), height, row.Z + offset), default);
            }

            if (row.HasPowerUp)
                Add(powerUps, powerUpPools[(int)row.PowerUp],
                    new Vector3(RunnerMotion.LaneX(row.GuideLane), 1f, row.PowerUpZ), row.PowerUp);
        }

        private PrefabPool PoolFor(ObstacleKind kind)
        {
            switch (kind)
            {
                case ObstacleKind.Low: return lowPool;
                case ObstacleKind.High: return highPool;
                case ObstacleKind.Full: return fullPool;
                default: return null;
            }
        }

        private static void Add(List<Item> list, PrefabPool pool, Vector3 position, PowerUpType powerUp) =>
            list.Add(new Item { Object = pool.Take(position), Pool = pool, PowerUp = powerUp });

        private static void Clear(List<Item> list, float beforeZ)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if (list[i].Object.transform.position.z < beforeZ) Recycle(list, i);
        }

        private static void Recycle(List<Item> list, int index)
        {
            list[index].Pool.Return(list[index].Object);
            list.RemoveAt(index);
        }
    }
}
