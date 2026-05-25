using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Webcompiler.Data;
using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public class ContainersRepository : IContainersRepository
    {
        private readonly AppDbContext _context;

        public ContainersRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ContainerData> CreateContainerAsync(ContainerData container)
        {
            await _context.ContainerData.AddAsync(container);
            await _context.SaveChangesAsync();
            return container;
        }

        public async Task<ContainerData> GetContainerByIdAsync(string id)
        {
            return await _context.ContainerData.FirstOrDefaultAsync(c => c.ContainerID == id);
        }

        public async Task<List<ContainerData>> GetAllContainersAsync()
        {
            return await _context.ContainerData.ToListAsync();
        }
    }
}
