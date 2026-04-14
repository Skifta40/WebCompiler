using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface IStudentsRepository
    {
        Task<Students?> GetStudentByIDAsync(int studentID);
        Task<Students?> GetStudentByNameAsync(string name);
        Task<List<Students>> GetAllStudentsAsync();
        Task<Students> AddStudentAsync(Students student);
        Task SaveChangesAsync();
    }
}
