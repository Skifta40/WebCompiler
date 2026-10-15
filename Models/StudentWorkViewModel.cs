namespace Webcompiler.Models
{
    public class StudentWorkViewModel
    {
        public Assessment Assessment { get; set; } = null!;
        public AssessmentSubmission? Submission { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Language { get; set; } = "python";
        public string? Error { get; set; }
    }
}
