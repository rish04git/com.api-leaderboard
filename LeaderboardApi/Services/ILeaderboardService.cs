using LeaderboardApi.Models;

namespace LeaderboardApi.Services
{
    public interface ILeaderboardService
    {
        void InitializeDatabase();
        Employee CreateEmployee(string name);
        Event CreateEvent(string name);
        Activity CreateActivity(string name);
        void AddActivityResult(ActivityResult result);

        List<(Employee Employee, int TotalScore)> GetTopScorers(int eventId, int topN);
        List<(Employee Employee, int Score)> GetTopScorersByActivity(int eventId, int activityId, int topN);
        Employee? GetWinner(int eventId);
        Employee? GetFastestFinisher(int eventId);
    }
}
