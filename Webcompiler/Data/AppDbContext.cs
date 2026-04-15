using Microsoft.EntityFrameworkCore;
using Webcompiler.Models;

namespace Webcompiler.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Students> Students { get; set; } = null!;
        public DbSet<ContainerData> ContainerData { get; set; } = null!;
        public DbSet<CodeExecData> CodeExecData { get; set; } = null!;
    }
}
