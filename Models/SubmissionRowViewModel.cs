namespace Webcompiler.Models
{
    public class SubmissionRowViewModel
    {
        public Students Student { get; set; } = null!;
        public AssessmentSubmission? Submission { get; set; }
    }
}
