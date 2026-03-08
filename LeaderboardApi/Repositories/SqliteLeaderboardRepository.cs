using Microsoft.Data.Sqlite;
using LeaderboardApi.Models;

namespace LeaderboardApi.Repositories
{
    internal static class LdSql
    {
        public const string CreateEmployees = @"CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)";

        public const string CreateEvents = @"CREATE TABLE IF NOT EXISTS Events (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)";

        public const string CreateActivities = @"CREATE TABLE IF NOT EXISTS Activities (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)";

        public const string CreateResults = @"CREATE TABLE IF NOT EXISTS ActivityResults (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EventId INTEGER NOT NULL,EmployeeId INTEGER NOT NULL,ActivityId INTEGER NOT NULL, Score INTEGER NOT NULL, TimeTakenSeconds REAL NOT NULL)";

        public const string InsertEmployee = "INSERT INTO Employees (Name) VALUES ($name); SELECT last_insert_rowid();";
        public const string InsertEvent = "INSERT INTO Events (Name) VALUES ($name); SELECT last_insert_rowid();";
        public const string InsertActivity = "INSERT INTO Activities (Name) VALUES ($name); SELECT last_insert_rowid();";
        public const string InsertResult = "INSERT INTO ActivityResults (EventId, EmployeeId, ActivityId, Score, TimeTakenSeconds) VALUES ($eventId, $employeeId, $activityId, $score, $time); SELECT last_insert_rowid();";

        public const string SelectResultsByEvent = "SELECT Id, EventId, EmployeeId, ActivityId, Score, TimeTakenSeconds FROM ActivityResults WHERE EventId = $eventId";
        public const string SelectResultsByActivity = "SELECT Id, EventId, EmployeeId, ActivityId, Score, TimeTakenSeconds FROM ActivityResults WHERE EventId = $eventId AND ActivityId = $activityId";

        public const string SelectAllEmployees = "SELECT Id, Name FROM Employees";
    }

    public class SqliteLeaderboardRepository : ILeaderboardRepository
    {
        private readonly string _connectionString;

        public SqliteLeaderboardRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.CreateEmployees;
            cmd.ExecuteNonQuery();
            cmd.CommandText = LdSql.CreateEvents;
            cmd.ExecuteNonQuery();
            cmd.CommandText = LdSql.CreateActivities;
            cmd.ExecuteNonQuery();
            cmd.CommandText = LdSql.CreateResults;
            cmd.ExecuteNonQuery();
        }

        public int CreateEmployee(Employee employee)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.InsertEmployee;
            cmd.Parameters.AddWithValue("$name", employee.Name ?? string.Empty);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int CreateEvent(Event ev)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.InsertEvent;
            cmd.Parameters.AddWithValue("$name", ev.Name ?? string.Empty);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int CreateActivity(Activity activity)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.InsertActivity;
            cmd.Parameters.AddWithValue("$name", activity.Name ?? string.Empty);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int AddActivityResult(ActivityResult result)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.InsertResult;
            cmd.Parameters.AddWithValue("$eventId", result.EventId);
            cmd.Parameters.AddWithValue("$employeeId", result.EmployeeId);
            cmd.Parameters.AddWithValue("$activityId", result.ActivityId);
            cmd.Parameters.AddWithValue("$score", result.Score);
            cmd.Parameters.AddWithValue("$time", result.TimeTakenSeconds);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<ActivityResult> GetResultsByEvent(int eventId)
        {
            var list = new List<ActivityResult>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.SelectResultsByEvent;
            cmd.Parameters.AddWithValue("$eventId", eventId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ActivityResult
                {
                    Id = reader.GetInt32(0),
                    EventId = reader.GetInt32(1),
                    EmployeeId = reader.GetInt32(2),
                    ActivityId = reader.GetInt32(3),
                    Score = reader.GetInt32(4),
                    TimeTakenSeconds = reader.GetDouble(5)
                });
            }
            return list;
        }

        public List<ActivityResult> GetResultsByActivity(int eventId, int activityId)
        {
            var list = new List<ActivityResult>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.SelectResultsByActivity;
            cmd.Parameters.AddWithValue("$eventId", eventId);
            cmd.Parameters.AddWithValue("$activityId", activityId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ActivityResult
                {
                    Id = reader.GetInt32(0),
                    EventId = reader.GetInt32(1),
                    EmployeeId = reader.GetInt32(2),
                    ActivityId = reader.GetInt32(3),
                    Score = reader.GetInt32(4),
                    TimeTakenSeconds = reader.GetDouble(5)
                });
            }
            return list;
        }

        public List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = LdSql.SelectAllEmployees;
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Employee
                {
                    Id = reader.GetInt32(0),
                    Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1)
                });
            }
            return list;
        }
    }
}
