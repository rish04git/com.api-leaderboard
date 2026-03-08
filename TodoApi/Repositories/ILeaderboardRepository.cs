using LeaderboardApi.Models;

namespace LeaderboardApi.Repositories
{
    public interface ILeaderboardRepository
    {
        void InitializeDatabase();
        int CreateEmployee(Employee employee);
        int CreateEvent(Event ev);
        int CreateActivity(Activity activity);
        int AddActivityResult(ActivityResult result);

        List<ActivityResult> GetResultsByEvent(int eventId);
        List<ActivityResult> GetResultsByActivity(int eventId, int activityId);

        List<Employee> GetAllEmployees();
    }
}
