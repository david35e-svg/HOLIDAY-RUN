using UnityEngine;
using UnityEngine.UI;

namespace HolidayRun
{
    public sealed class RunHudPresenter : MonoBehaviour
    {
        [SerializeField] private RunSession session;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text coinText;
        [SerializeField] private Text distanceText;

        private void OnEnable()
        {
            if (session == null) return;
            session.ScoreChanged += UpdateScore;
            session.CoinCountChanged += UpdateCoins;
            UpdateScore(session.Score);
            UpdateCoins(session.Coins);
        }

        private void OnDisable()
        {
            if (session == null) return;
            session.ScoreChanged -= UpdateScore;
            session.CoinCountChanged -= UpdateCoins;
        }

        private void Update()
        {
            if (session != null && distanceText != null)
                distanceText.text = $"{Mathf.FloorToInt(session.Distance)} מ׳";
        }

        private void UpdateScore(int value)
        {
            if (scoreText != null) scoreText.text = value.ToString("N0");
        }

        private void UpdateCoins(int value)
        {
            if (coinText != null) coinText.text = value.ToString("N0");
        }
    }
}
