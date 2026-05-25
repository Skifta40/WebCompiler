using Webcompiler.Models;

namespace Webcompiler.Repositories
{
    public interface IContainersRepository
    {
        Task<List<ContainerData>> GetAllContainersAsync();
        Task<ContainerData> GetContainerByIdAsync(string id);
        Task<ContainerData> CreateContainerAsync(ContainerData container);

    }
}
