using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface ICodeRepository
    {
        Task<List<CodeExecData>> GetAllCodeExecutionDataAsync();
        Task<CodeExecData> AddCodeExecutionDataAsync(CodeExecData codeExecData);
        Task<List<CodeExecData>> GetRecentRunsByStudentAsync(int studentId, int take = 50);
        Task<Dictionary<int, StudentRunStats>> GetRunStatsByStudentAsync(IEnumerable<int> studentIds);
    }
}
