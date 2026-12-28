using System;
using UnityEngine;

namespace HolidayRun
{
    /// <summary>Owns the game state. Every transition goes through here.</summary>
    public sealed class GameManager : MonoBehaviour
    {
        public event Action RunStarted;
        public event Action RunEnded;
        public event Action<GameState> StateChanged;

        public GameState State { get; private set; } = GameState.MainMenu;

        public void StartRun()
        {
            if (State == GameState.Playing) return;
            RunStarted?.Invoke();
            SetState(GameState.Playing);
        }

        public void PauseRun()
        {
            if (State == GameState.Playing) SetState(GameState.Paused);
        }

        public void ResumeRun()
        {
            if (State == GameState.Paused) SetState(GameState.Playing);
        }

        public void EndRun()
        {
            if (State != GameState.Playing) return;
            RunEnded?.Invoke();
            SetState(GameState.Results);
        }

        public void ReturnToMenu()
        {
            if (State == GameState.MainMenu) return;
            // Leaving a paused run still counts what was collected.
            if (State == GameState.Paused) RunEnded?.Invoke();
            SetState(GameState.MainMenu);
        }

        private void SetState(GameState next)
        {
            State = next;
            Time.timeScale = next == GameState.Paused ? 0f : 1f;
            StateChanged?.Invoke(next);
        }

        // Incoming call, app switch or screen lock: never let the run continue unseen.
        private void OnApplicationPause(bool paused)
        {
            if (paused) PauseRun();
        }

        private void OnDestroy() => Time.timeScale = 1f;
    }
}
