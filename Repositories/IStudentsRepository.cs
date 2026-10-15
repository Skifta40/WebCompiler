using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface IStudentsRepository
    {
        Task<Students> AddStudentAsync(Students student);
        Task<List<Students>> GetAllStudentsAsync();
        Task<Students?> GetStudentByIDAsync(int studentID);
        Task<Students?> GetStudentByNameAsync(string name);
        Task<Students?> GetStudentByEmailAsync(string email);
        Task<List<Students>> GetStudentsByProfessorAsync(int professorId, string? search = null, StudentStatus? status = null);
        Task<Students?> GetStudentForProfessorAsync(int studentId, int professorId);
        Task<List<string>> GetCoursesByProfessorAsync(int professorId);
        Task SaveChangesAsync();
    }
}
