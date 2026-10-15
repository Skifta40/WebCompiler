namespace Webcompiler.Models
{
    public class SubmissionsViewModel
    {
        public Assessment Assessment { get; set; } = null!;
        public List<SubmissionRowViewModel> Rows { get; set; } = new();
    }
}
