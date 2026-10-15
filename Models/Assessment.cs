using System.ComponentModel.DataAnnotations;

namespace Webcompiler.Models
{
    public class Assessment
    {
        [Key] public int AssessmentID { get; set; }
        public int ProfessorID { get; set; }
        public Professor? Professor { get; set; }
        public string Course { get; set; } = string.Empty;   
        public AssessmentType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MaxScore { get; set; } = 100;
        public DateTime? DueAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<AssessmentSubmission> Submissions { get; set; } = new();
    }
}