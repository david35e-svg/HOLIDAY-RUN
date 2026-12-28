#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace HolidayRun
{
    /// <summary>Development builds only: "-demo FOLDER" plays by itself, saves screenshots and quits.</summary>
    public sealed class DemoRecorder : MonoBehaviour
    {
        private static string folder;
        private GameManager game;
        private RunDirector run;
        private PlayerRunnerController player;
        private CourseSpawner course;
        private bool drive;
        private float lastZ;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Launch()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-demo");
            if (index < 0 || index + 1 >= args.Length) return;
            folder = args[index + 1];
            LocalSaveService.Folder = folder; // never touch the player's real save
            Application.runInBackground = true;
            var recorder = new GameObject("DemoRecorder").AddComponent<DemoRecorder>();
            DontDestroyOnLoad(recorder.gameObject);
        }

        private IEnumerator Start()
        {
            yield return null;
            game = FindAnyObjectByType<GameManager>();
            run = FindAnyObjectByType<RunDirector>();
            player = FindAnyObjectByType<PlayerRunnerController>();
            course = FindAnyObjectByType<CourseSpawner>();

            yield return Shot("1-menu", 1f);
            drive = true;
            game.StartRun();
            yield return Shot("2-run", 4f);
            yield return Shot("3-run", 9f);
            yield return Shot("4-run", 12f);
            game.PauseRun();
            yield return Shot("5-pause", 0.5f);
            game.ResumeRun();
            yield return Shot("6-run", 15f);
            Debug.Log($"DEMO state={game.State} distance={run.Session.Distance:F0} coins={run.Session.Coins} fps={Time.frameCount / Time.realtimeSinceStartup:F0}");
            drive = false; // stop steering and crash
            float limit = Time.realtimeSinceStartup + 40f;
            while (game.State == GameState.Playing && Time.realtimeSinceStartup < limit) yield return null;
            Debug.Log($"DEMO crashed={game.State == GameState.Results}");
            yield return Shot("7-results", 0.5f);
            game.StartRun();
            yield return new WaitForSecondsRealtime(1.5f);
            Debug.Log($"DEMO restart state={game.State} distance={run.Session.Distance:F0} coins={run.Session.Coins}");
            int banked = run.Save.coins;
            drive = true;
            yield return new WaitForSecondsRealtime(5f);
            game.PauseRun();
            game.ReturnToMenu();
            Debug.Log($"DEMO quit to menu: z={player.Z:F0} run coins={run.Session.Coins} banked={run.Save.coins - banked}");
            yield return Shot("8-menu", 0.5f);
            Application.Quit();
        }

        private void Update()
        {
            if (!drive || game.State != GameState.Playing) return;
            float speed = Mathf.Max(1f, (player.Z - lastZ) / Mathf.Max(0.001f, Time.deltaTime));
            lastZ = player.Z;
            AutoPilot.Drive(player.Motion, player.Z, speed, course.Rows);
        }

        private static IEnumerator Shot(string name, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
            yield return new WaitForSecondsRealtime(0.3f);
        }
    }
}
#endif
