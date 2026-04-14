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

        // ADD THIS SECTION BELOW
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Students>(entity =>
            {
                // This ensures EF Core looks for the exact table name "Students"
                entity.ToTable("Students");

                // This ensures the primary key is mapped correctly
                entity.HasKey(e => e.StudentID);

                // This fixes the search error by forcing the column to be treated as 'text'
                entity.Property(e => e.Name)
                    .HasColumnName("Name")
                    .HasColumnType("text");
            });
        }
    }
}
