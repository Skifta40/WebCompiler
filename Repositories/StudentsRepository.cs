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

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var realError = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine(realError);
            }

        }
    }
}
