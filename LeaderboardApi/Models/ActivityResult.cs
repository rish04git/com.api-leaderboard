namespace LeaderboardApi.Models
{
    public class ActivityResult
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int EmployeeId { get; set; }
        public int ActivityId { get; set; }
        public int Score { get; set; }
        public double TimeTakenSeconds { get; set; }
    }
}
