using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface ICodeRepository
    {
        Task<List<CodeExecData>> GetAllCodeExecutionDataAsync();
        Task<CodeExecData> AddCodeExecutionDataAsync(CodeExecData codeExecData);
    }
}
