using System.ComponentModel.DataAnnotations;

namespace Webcompiler.Models
{
    public class AssessmentSubmission
    {
        [Key] public int SubmissionID { get; set; }
        public int AssessmentID { get; set; }
        public Assessment? Assessment { get; set; }
        public int StudentID { get; set; }
        public Students? Student { get; set; }
        public string Language { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public int? Score { get; set; }          
        public string? Feedback { get; set; }
        public DateTime? GradedAt { get; set; }
    }
}
