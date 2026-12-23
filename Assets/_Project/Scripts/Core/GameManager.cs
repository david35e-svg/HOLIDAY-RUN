using UnityEngine;
using UnityEngine.Events;

namespace HolidayRun
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private GameState initialState = GameState.MainMenu;
        [SerializeField] private UnityEvent onRunStarted;
        [SerializeField] private UnityEvent onRunEnded;

        public GameState State { get; private set; }
        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            State = initialState;
            Time.timeScale = 1f;
        }

        public void StartRun()
        {
            SetState(GameState.Playing);
            onRunStarted?.Invoke();
        }

        public void PauseRun()
        {
            if (State != GameState.Playing) return;
            SetState(GameState.Paused);
            Time.timeScale = 0f;
        }

        public void ResumeRun()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
        }

        public void EndRun()
        {
            if (State != GameState.Playing) return;
            Time.timeScale = 1f;
            SetState(GameState.Results);
            onRunEnded?.Invoke();
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            SetState(GameState.MainMenu);
        }

        private void SetState(GameState nextState)
        {
            State = nextState;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
        }
    }
}
