namespace Webcompiler.Models
{
    public class AssessmentRowViewModel
    {
        public Assessment Assessment { get; set; } = null!;
        public int StudentCount { get; set; }
        public int SubmittedCount { get; set; }
        public int GradedCount { get; set; }
    }
}
