using Microsoft.EntityFrameworkCore;
using Webcompiler.Data;
using Webcompiler.Models;
using static Webcompiler.Repositories.ProfessorsRepository;

namespace Webcompiler.Repositories
{
    public class ProfessorsRepository : IProfessorsRepository
    {
        private readonly AppDbContext _context;
        public ProfessorsRepository(AppDbContext context) => _context = context;

        public Task<Professor?> GetByNameAsync(string name) =>
            _context.Professors.AsNoTracking().FirstOrDefaultAsync(p => p.Name == name.Trim());

        public Task<Professor?> GetByIdAsync(int id) =>
            _context.Professors.AsNoTracking().FirstOrDefaultAsync(p => p.ProfessorID == id);

        public async Task AddAsync(Professor professor) =>
            await _context.Professors.AddAsync(professor);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
