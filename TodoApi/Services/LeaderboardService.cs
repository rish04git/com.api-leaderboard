using LeaderboardApi.Models;
using LeaderboardApi.Repositories;

namespace LeaderboardApi.Services
{
    public class LeaderboardService : ILeaderboardService
    {
        private readonly ILeaderboardRepository _repo;

        public LeaderboardService(ILeaderboardRepository repo)
        {
            _repo = repo;
        }

        public void InitializeDatabase() => _repo.InitializeDatabase();

        public Employee CreateEmployee(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required", nameof(name));
            var id = _repo.CreateEmployee(new Employee { Name = name });
            return new Employee { Id = id, Name = name };
        }

        public Event CreateEvent(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Event name required", nameof(name));
            var id = _repo.CreateEvent(new Event { Name = name });
            return new Event { Id = id, Name = name };
        }

        public Activity CreateActivity(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Activity name required", nameof(name));
            var id = _repo.CreateActivity(new Activity { Name = name });
            return new Activity { Id = id, Name = name };
        }

        public void AddActivityResult(ActivityResult result)
        {
            if (result.Score < 0 || result.Score > 5) throw new ArgumentOutOfRangeException(nameof(result.Score), "Score must be between 0 and 5");
            _repo.AddActivityResult(result);
        }

        public List<(Employee Employee, int TotalScore)> GetTopScorers(int eventId, int topN)
        {
            var results = _repo.GetResultsByEvent(eventId);
            var employees = _repo.GetAllEmployees().ToDictionary(e => e.Id);
            var totals = results.GroupBy(r => r.EmployeeId)
                .Select(g => new { EmployeeId = g.Key, Total = g.Sum(x => x.Score) })
                .OrderByDescending(x => x.Total)
                .Take(topN)
                .Select(x => (employees[x.EmployeeId], x.Total)).ToList();
            return totals;
        }

        public List<(Employee Employee, int Score)> GetTopScorersByActivity(int eventId, int activityId, int topN)
        {
            var results = _repo.GetResultsByActivity(eventId, activityId);
            var employees = _repo.GetAllEmployees().ToDictionary(e => e.Id);
            var top = results.OrderByDescending(r => r.Score)
                .ThenBy(r => r.TimeTakenSeconds)
                .Take(topN)
                .Select(r => (employees[r.EmployeeId], r.Score)).ToList();
            return top;
        }

        public Employee? GetWinner(int eventId)
        {
            var top = GetTopScorers(eventId, 1);
            return top.FirstOrDefault().Employee;
        }

        public Employee? GetFastestFinisher(int eventId)
        {
            var results = _repo.GetResultsByEvent(eventId);
            var employees = _repo.GetAllEmployees().ToDictionary(e => e.Id);
            
            var times = results.GroupBy(r => r.EmployeeId)
                .Select(g => new { EmployeeId = g.Key, TotalTime = g.Sum(x => x.TimeTakenSeconds), Activities = g.Select(x => x.ActivityId).Distinct().Count() })
                .Where(x => x.Activities > 0)
                .OrderBy(x => x.TotalTime)
                .FirstOrDefault();
            if (times == null) return null;
            return employees[times.EmployeeId];
        }
    }
}
