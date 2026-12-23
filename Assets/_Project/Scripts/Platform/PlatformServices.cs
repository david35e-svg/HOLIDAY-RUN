namespace HolidayRun
{
    // Platform adapters (ads, billing, haptics, online identity) should be injected
    // behind interfaces. Core gameplay must never directly depend on a vendor SDK.
    public interface IRewardedAdsService
    {
        bool IsReady { get; }
        void ShowRewarded(System.Action<bool> completed);
    }

    public interface IPurchaseService
    {
        void Purchase(string productId, System.Action<bool> completed);
        void Restore(System.Action<bool> completed);
    }

    public interface ILeaderboardService
    {
        void SubmitScore(string leaderboardId, int score, System.Action<bool> completed);
    }
}
