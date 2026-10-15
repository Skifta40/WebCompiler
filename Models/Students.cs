using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webcompiler.Models
{
    public class Students
    {
        [Key]
        public int StudentID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Course { get; set; } = string.Empty;

        public StudentStatus Status { get; set; } = StudentStatus.Active;

        public int? ProfessorID { get; set; }
        public Professor? Professor { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}