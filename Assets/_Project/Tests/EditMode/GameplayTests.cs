using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace HolidayRun.Tests
{
    public sealed class GameplayTests
    {
        private static CourseRow Wall(ObstacleKind kind) => new CourseRow { Z = 0f, Left = kind, Center = kind, Right = kind };

        [Test]
        public void EveryGeneratedCourseCanBeSurvived([NUnit.Framework.Range(1, 25)] int seed, [Values(30, 60, 144)] int fps)
        {
            var generator = new CourseGenerator(seed);
            var runner = new RunnerMotion();
            var rows = new List<CourseRow>();
            float z = 0f, dt = 1f / fps;
            for (float t = 0f; t < 240f; t += dt)
            {
                float speed = RunSpeed.At(t);
                while (generator.NextZ < z + 110f) rows.Add(generator.Next(speed, RunSpeed.Difficulty(t)));
                while (rows[0].Z < z - 10f) rows.RemoveAt(0);
                AutoPilot.Drive(runner, z, speed, rows);
                runner.Step(dt);
                z += speed * dt;
                foreach (CourseRow row in rows)
                    Assert.IsFalse(CourseCollision.Hits(row, runner, z), $"Hit at {z:F0} m: {row.Left} {row.Center} {row.Right}");
            }
        }

        [Test]
        public void ObstaclesRequireTheRightAction()
        {
            var runner = new RunnerMotion();
            foreach (ObstacleKind kind in new[] { ObstacleKind.Low, ObstacleKind.High, ObstacleKind.Full })
                Assert.IsTrue(CourseCollision.Hits(Wall(kind), runner, 0f), kind + " must stop a standing runner");
            Assert.IsFalse(CourseCollision.Hits(Wall(ObstacleKind.None), runner, 0f));

            runner.Slide();
            Assert.IsFalse(CourseCollision.Hits(Wall(ObstacleKind.High), runner, 0f));
            Assert.IsTrue(CourseCollision.Hits(Wall(ObstacleKind.Low), runner, 0f));

            runner.Reset();
            runner.Jump();
            for (int i = 0; i < 16; i++) runner.Step(0.02f);
            Assert.IsFalse(CourseCollision.Hits(Wall(ObstacleKind.Low), runner, 0f));
            Assert.IsTrue(CourseCollision.Hits(Wall(ObstacleKind.Full), runner, 0f));
        }

        [Test]
        public void RunnerStaysInsideThreeLanes()
        {
            var runner = new RunnerMotion();
            for (int i = 0; i < 5; i++) runner.MoveRight();
            Assert.AreEqual(2, runner.Lane);
            for (int i = 0; i < 5; i++) runner.MoveLeft();
            Assert.AreEqual(0, runner.Lane);
        }

        [Test]
        public void PowerUpsRunIndependently()
        {
            var powerUps = new PowerUpController();
            powerUps.Activate(PowerUpType.Shield);
            powerUps.Activate(PowerUpType.SpeedBoost);
            powerUps.Tick(5f);
            Assert.IsFalse(powerUps.IsActive(PowerUpType.SpeedBoost));
            Assert.IsTrue(powerUps.ConsumeShield());
            Assert.IsFalse(powerUps.ConsumeShield());
        }

        [TestCase("שלום", "םולש")]
        [TestCase("שיא: 1,250", "1,250 :איש")]
        [TestCase("(חנוכה)", "(הכונח)")]
        [TestCase("II", "II")]
        public void HebrewIsReorderedForDisplay(string source, string expected) =>
            Assert.AreEqual(expected, HebrewText.Visual(source));

        [Test]
        public void InterfaceFontIsShippedWithTheGame()
        {
            var font = UnityEngine.Resources.Load<UnityEngine.Font>("Heebo");
            Assert.IsNotNull(font);
            for (char letter = 'א'; letter <= 'ת'; letter++) Assert.IsTrue(font.HasCharacter(letter), letter.ToString());
        }

        [Test]
        public void DamagedSaveFallsBackToBackup()
        {
            string folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            LocalSaveService.Folder = folder;
            try
            {
                Assert.AreEqual(0, LocalSaveService.Load().coins);
                LocalSaveService.Save(new PlayerSaveData { coins = 10 });
                LocalSaveService.Save(new PlayerSaveData { coins = 20 });
                Assert.AreEqual(20, LocalSaveService.Load().coins);

                File.WriteAllText(Path.Combine(folder, "save.json"), "{ broken");
                Assert.AreEqual(10, LocalSaveService.Load().coins);
            }
            finally
            {
                LocalSaveService.Folder = null;
                Directory.Delete(folder, true);
            }
        }
    }
}
