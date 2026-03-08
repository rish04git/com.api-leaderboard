using LeaderboardApi.Services;
using LeaderboardApi.Repositories;
using LeaderboardApi.Models;

namespace LeaderboardApi.Tests
{

    public class LeaderboardTests
    {
        private ILeaderboardService CreateServiceWithTempDb()
        {
            var tempFile = Path.GetTempFileName();
            var connectionString = $"Data Source={tempFile}";
            var repo = new SqliteLeaderboardRepository(connectionString);
            repo.InitializeDatabase();
            var service = new LeaderboardService(repo);
            return service;
        }

        [Fact]
        public void Top10_ReturnsLessWhenFew()
        {
            var service = CreateServiceWithTempDb();
            var e1 = service.CreateEmployee("A");
            var e2 = service.CreateEmployee("B");
            var ev = service.CreateEvent("E1");
            var a1 = service.CreateActivity("Act1");

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 10 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a1.Id, Score = 3, TimeTakenSeconds = 20 });

            var top = service.GetTopScorers(ev.Id, 10);
            Assert.Equal(2, top.Count);
            Assert.Equal(e1.Id, top[0].Employee.Id);
        }

        [Fact]
        public void Top5_ByActivity_ReturnsCorrectOrder()
        {
            var service = CreateServiceWithTempDb();
            var e1 = service.CreateEmployee("A");
            var e2 = service.CreateEmployee("B");
            var e3 = service.CreateEmployee("C");
            var ev = service.CreateEvent("E1");
            var a1 = service.CreateActivity("Act1");

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 30 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 10 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e3.Id, ActivityId = a1.Id, Score = 4, TimeTakenSeconds = 5 });

            var top = service.GetTopScorersByActivity(ev.Id, a1.Id, 5);
            Assert.Equal(3, top.Count);

            Assert.Equal(e2.Id, top[0].Employee.Id);
            Assert.Equal(e1.Id, top[1].Employee.Id);
        }

        [Fact]
        public void Winner_IsHighestTotal()
        {
            var service = CreateServiceWithTempDb();
            var e1 = service.CreateEmployee("A");
            var e2 = service.CreateEmployee("B");
            var ev = service.CreateEvent("E1");
            var a1 = service.CreateActivity("Act1");
            var a2 = service.CreateActivity("Act2");

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 10 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a2.Id, Score = 4, TimeTakenSeconds = 20 });

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 5 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a2.Id, Score = 3, TimeTakenSeconds = 5 });

            var winner = service.GetWinner(ev.Id);
            Assert.NotNull(winner);
            Assert.Equal(e1.Id, winner!.Id);
        }

        [Fact]
        public void FastestFinisher_IsByTotalTime()
        {
            var service = CreateServiceWithTempDb();
            var e1 = service.CreateEmployee("A");
            var e2 = service.CreateEmployee("B");
            var ev = service.CreateEvent("E1");
            var a1 = service.CreateActivity("Act1");
            var a2 = service.CreateActivity("Act2");

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 10 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e1.Id, ActivityId = a2.Id, Score = 4, TimeTakenSeconds = 20 });

            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a1.Id, Score = 5, TimeTakenSeconds = 5 });
            service.AddActivityResult(new ActivityResult { EventId = ev.Id, EmployeeId = e2.Id, ActivityId = a2.Id, Score = 3, TimeTakenSeconds = 5 });

            var fastest = service.GetFastestFinisher(ev.Id);
            Assert.NotNull(fastest);
            Assert.Equal(e2.Id, fastest!.Id);
        }
    }

}