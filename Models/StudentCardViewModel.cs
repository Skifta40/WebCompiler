namespace Webcompiler.Models
{
    public class StudentCardViewModel
    {
        public Students Student { get; set; } = null!;
        public int TotalRuns { get; set; }
        public int SuccessRatePercent { get; set; }
        public DateTime? LastRunAt { get; set; }
        public int AssignedCount { get; set; }
        public int SubmittedCount { get; set; }
        public int ProgressPercent { get; set; }
        public int? AvgScorePercent { get; set; }
        public int TestsTaken { get; set; }
    }
}
