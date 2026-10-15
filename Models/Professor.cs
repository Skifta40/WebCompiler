using System.ComponentModel.DataAnnotations;

namespace Webcompiler.Models
{
    public class Professor
    {
        [Key]
        public int ProfessorID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Students> Students { get; set; } = new();
    }
}
