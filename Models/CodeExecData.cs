using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webcompiler.Models
{
    [Table("CodeExecData")]
    public class CodeExecData
    {
        [Key]
        [Column("CodeID")]
        public int CodeID { get; set; }

        [Column("Name")]
        public string Name  { get; set; }

        [Column("ContainerID")]
        public string ContainerID { get; set; }

        [Column("StudentID")]
        public int StudentID { get; set; }

        [Column("Language")] 
        public string Language { get; set; } = string.Empty;

        [Column("Code")] 
        public string Code { get; set; } = string.Empty;

        [Column("Output")] 
        public string Output { get; set; } = string.Empty;

        [Column("Success")] 
        public bool Success { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
