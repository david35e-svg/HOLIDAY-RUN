using UnityEngine;

namespace HolidayRun
{
    public sealed class SaveCoordinator : MonoBehaviour
    {
        [SerializeField] private RunSession session;

        public void SaveRunResult()
        {
            PlayerSaveData data = LocalSaveService.Load();
            if (session != null)
            {
                data.coins += session.Coins;
                data.bestScore = Mathf.Max(data.bestScore, session.Score);
            }
            LocalSaveService.Save(data);
        }
    }
}
