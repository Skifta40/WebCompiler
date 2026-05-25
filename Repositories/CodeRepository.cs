using Webcompiler.Data;
using Webcompiler.Models;
using Microsoft.EntityFrameworkCore;

namespace Webcompiler.Repositories
{
    public class CodeRepository : ICodeRepository
    {
        private readonly AppDbContext _context;
        public CodeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CodeExecData> AddCodeExecutionDataAsync(CodeExecData codeExecData)
        {
            await _context.AddAsync(codeExecData);
            return codeExecData;
        }

        public async Task<List<CodeExecData>> GetAllCodeExecutionDataAsync()
        {
            return await _context.CodeExecData.ToListAsync();
        }
    }
}
