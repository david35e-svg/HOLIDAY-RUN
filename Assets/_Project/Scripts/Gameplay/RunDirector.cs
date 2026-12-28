using UnityEngine;

namespace HolidayRun
{
    /// <summary>Runs one frame of gameplay in a fixed order. The rules live in the systems it calls.</summary>
    public sealed class RunDirector : MonoBehaviour
    {
        private const float MaxStep = 0.02f;
        private const float GraceAfterShield = 1.5f;
        private const float GraceAfterBoost = 1f;

        [SerializeField] private GameManager game;
        [SerializeField] private PlayerRunnerController player;
        [SerializeField] private CourseSpawner course;
        [SerializeField] private TrackSpawner track;
        [SerializeField] private AudioService sound;

        public RunSession Session { get; } = new RunSession();
        public PowerUpController PowerUps { get; } = new PowerUpController();
        public PlayerSaveData Save { get; private set; }
        public bool IsNewBest { get; private set; }

        private readonly RunnerInput input = new RunnerInput();
        private float elapsed;
        private float grace;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Save = LocalSaveService.Load();
            game.RunStarted += BeginRun;
            game.RunEnded += FinishRun;
            game.StateChanged += state => { if (state == GameState.MainMenu) ResetScene(); };
        }

        private void Start() => ResetScene();

        private void ResetScene()
        {
            player.ResetRunner();
            track.ResetTrack();
            course.ResetCourse(System.Environment.TickCount);
        }

        private void BeginRun()
        {
            elapsed = grace = 0f;
            IsNewBest = false;
            Session.Reset();
            PowerUps.Reset();
            input.Reset();
            ResetScene();
            course.Advance(0f, RunSpeed.Start, 0f);
        }

        private void FinishRun()
        {
            IsNewBest = Session.Score > Save.bestScore;
            Save.coins += Session.Coins;
            Save.bestScore = Mathf.Max(Save.bestScore, Session.Score);
            LocalSaveService.Save(Save);
        }

        private void Update()
        {
            if (game.State != GameState.Playing) return;

            bool wasGrounded = player.Motion.Grounded;
            input.Read(player.Motion);
            if (wasGrounded && !player.Motion.Grounded) sound.PlayJump();

            // Small steps, so that a slow frame cannot carry the runner through an obstacle.
            float frame = Mathf.Min(Time.deltaTime, 0.1f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(frame / MaxStep));
            float dt = frame / steps;
            for (int i = 0; i < steps && game.State == GameState.Playing; i++) Step(dt);
            player.Pose(PowerUps.IsActive(PowerUpType.Shield) || PowerUps.IsActive(PowerUpType.SpeedBoost) || grace > 0f);
        }

        private void Step(float dt)
        {
            elapsed += dt;
            float baseSpeed = RunSpeed.At(elapsed);
            float speed = baseSpeed * PowerUps.SpeedMultiplier;
            player.Step(speed, dt);
            Session.AddDistance(speed * dt, PowerUps.ScoreMultiplier);

            // Rows are spaced for the normal speed; a boost makes the runner invulnerable.
            course.Advance(player.Z, baseSpeed, RunSpeed.Difficulty(elapsed));
            track.Advance(player.Z);

            Vector3 center = new Vector3(player.Motion.X, player.Motion.Y + player.Motion.Height * 0.5f, player.Z);
            int coins = course.CollectCoins(center, PowerUps.IsActive(PowerUpType.CoinMagnet), dt);
            if (coins > 0)
            {
                Session.AddCoins(coins, PowerUps.ScoreMultiplier);
                sound.PlayCoin();
            }
            if (course.TryTakePowerUp(center, out PowerUpType type))
            {
                PowerUps.Activate(type);
                sound.PlayPowerUp();
            }

            grace = Mathf.Max(0f, grace - dt);
            PowerUps.Tick(dt);
            if (PowerUps.IsActive(PowerUpType.SpeedBoost)) grace = Mathf.Max(grace, GraceAfterBoost);
            if (grace > 0f || !course.Hits(player.Motion, player.Z)) return;

            sound.PlayHit();
            if (PowerUps.ConsumeShield()) grace = GraceAfterShield;
            else game.EndRun();
        }
    }
}
