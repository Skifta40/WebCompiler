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

        public async Task<List<CodeExecData>> GetAllCodeExecutionDataAsync()
        {
            return await _context.CodeExecData.ToListAsync();
        }

        public async Task<CodeExecData> AddCodeExecutionDataAsync(CodeExecData codeExecData)
        {
            await _context.CodeExecData.AddAsync(codeExecData);
            await _context.SaveChangesAsync();
            return codeExecData;
        }

        public async Task<List<CodeExecData>> GetRecentRunsByStudentAsync(int studentId, int take = 50)
        {
            return await _context.CodeExecData.AsNoTracking()
                .Where(c => c.StudentID == studentId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(take)
                .ToListAsync();
        }

        public async Task<Dictionary<int, StudentRunStats>> GetRunStatsByStudentAsync(IEnumerable<int> studentIds)
        {
            var ids = studentIds.ToList();
            var rows = await _context.CodeExecData.AsNoTracking()
                .Where(c => ids.Contains(c.StudentID))
                .GroupBy(c => c.StudentID)
                .Select(g => new
                {
                    StudentID = g.Key,
                    Total = g.Count(),
                    Ok = g.Count(c => c.Success),
                    Last = g.Max(c => (DateTime?)c.CreatedAt)
                })
                .ToListAsync();

            return rows.ToDictionary(r => r.StudentID, r => new StudentRunStats(r.Total, r.Ok, r.Last));
        }
    }
}
