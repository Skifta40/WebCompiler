using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webcompiler.Models
{
    [Table("ContainerData")]
    public class ContainerData
    {
        [Key]
        [Column("ContainerID")]
        public string ContainerID { get; set; }

        [Column("ContainerName")]
        public string ContainerName { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("StudentID")]
        public int? StudentID { get; set; }

    }
}
