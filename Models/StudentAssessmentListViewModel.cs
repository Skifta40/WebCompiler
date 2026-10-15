namespace Webcompiler.Models
{
    public class StudentAssessmentListViewModel
    {
        public AssessmentType Type { get; set; }
        public List<StudentAssessmentItem> Items { get; set; } = new();
    }
}
