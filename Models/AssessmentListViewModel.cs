namespace Webcompiler.Models
{
    public class AssessmentListViewModel
    {
        public AssessmentType Type { get; set; }
        public List<AssessmentRowViewModel> Rows { get; set; } = new();
    }
}
