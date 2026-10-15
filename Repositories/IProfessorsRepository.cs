using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface IProfessorsRepository
    {
        Task<Professor?> GetByNameAsync(string name);
        Task<Professor?> GetByIdAsync(int id);
        Task AddAsync(Professor professor);
        Task SaveChangesAsync();
    }
}
