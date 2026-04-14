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

        [Column("Path")]
        public string Path { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
