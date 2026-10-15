using Microsoft.EntityFrameworkCore;
using Webcompiler.Data;
using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly AppDbContext _context;

        public StudentsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Students> AddStudentAsync(Students student)
        {
            await _context.Students.AddAsync(student, CancellationToken.None);
            return student;
        }

        public async Task<List<Students>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Students?> GetStudentByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLowerInvariant();
            return await _context.Students.FirstOrDefaultAsync(s => s.Email == normalized);
        }

        public async Task<Students?> GetStudentByIDAsync(int studentID)
        {
            return await _context.Students.FindAsync(studentID);
        }

        public async Task<Students?> GetStudentByNameAsync(string name)
        {
            try
            {
                string searchName = name?.Trim() ?? string.Empty;

                Console.WriteLine($"Searching for student with name: [{searchName}]");

                return await _context.Students.FirstOrDefaultAsync(s => s.Name == searchName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetStudentByNameAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Students>> GetStudentsByProfessorAsync(int professorId, string? search = null, StudentStatus? status = null)
        {
            var query = _context.Students.AsNoTracking().Where(s => s.ProfessorID == professorId);

            if (status.HasValue)
                query = query.Where(s => s.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(s => EF.Functions.ILike(s.Name, pattern) || EF.Functions.ILike(s.Email, pattern));
            }

            return await query.OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<Students?> GetStudentForProfessorAsync(int studentId, int professorId)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.StudentID == studentId && s.ProfessorID == professorId);
        }

        public async Task<List<string>> GetCoursesByProfessorAsync(int professorId)
        {
            return await _context.Students.AsNoTracking()
                .Where(s => s.ProfessorID == professorId && s.Course != "")
                .Select(s => s.Course)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                throw;
            }

        }
    }
}
