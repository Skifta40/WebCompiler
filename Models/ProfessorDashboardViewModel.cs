using Webcompiler.Services;

namespace Webcompiler.Models
{
    public class ProfessorDashboardViewModel
    {
        public string ProfessorName { get; set; } = string.Empty;
        public List<StudentCardViewModel> Students { get; set; } = new();
        public int TotalEnrolled { get; set; }
        public int ActiveCount { get; set; }
        public int SuspendedCount { get; set; }
        public ClusterStatus Cluster { get; set; } = null!;
        public string? Search { get; set; }
        public StudentStatus? StatusFilter { get; set; }
    }
}
