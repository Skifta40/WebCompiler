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

        public DbSet<Professor> Professors { get; set; } = null!;
        public DbSet<Assessment> Assessments { get; set; } = null!;
        public DbSet<AssessmentSubmission> AssessmentSubmissions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Professor>().HasIndex(p => p.Name).IsUnique();

            modelBuilder.Entity<Students>(e =>
            {
                e.HasIndex(s => s.Email).IsUnique();
                e.Property(s => s.Status).HasConversion<string>();
                e.HasOne(s => s.Professor).WithMany(p => p.Students)
                 .HasForeignKey(s => s.ProfessorID).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Assessment>(e =>
            {
                e.Property(a => a.Type).HasConversion<string>();
                e.HasOne(a => a.Professor).WithMany()
                 .HasForeignKey(a => a.ProfessorID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AssessmentSubmission>(e =>
            {
                // one submission per student per assessment; resubmitting updates it
                e.HasIndex(s => new { s.AssessmentID, s.StudentID }).IsUnique();
                e.HasOne(s => s.Assessment).WithMany(a => a.Submissions)
                 .HasForeignKey(s => s.AssessmentID).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(s => s.Student).WithMany()
                 .HasForeignKey(s => s.StudentID).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
