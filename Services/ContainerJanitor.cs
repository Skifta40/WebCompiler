using Docker.DotNet;
using Docker.DotNet.Models;

namespace Webcompiler.Services
{
    public class ContainerJanitor : BackgroundService
    {
        private readonly ILogger<ContainerJanitor> _logger;

        public ContainerJanitor(ILogger<ContainerJanitor> logger) => _logger = logger;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try { await SweepAsync(stoppingToken); }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { _logger.LogWarning(ex, "Container sweep failed"); }

                try { await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }

        private static async Task SweepAsync(CancellationToken ct)
        {
            using var client = new DockerClientConfiguration().CreateClient();

            var containers = await client.Containers.ListContainersAsync(new ContainersListParameters
            {
                All = true,
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["label"] = new Dictionary<string, bool>
                    {
                        [$"{CodeExecutionService.LabelKey}={CodeExecutionService.LabelValue}"] = true
                    }
                }
            }, ct);

            var cutoff = DateTime.UtcNow.AddMinutes(-5);
            foreach (var c in containers.Where(c => c.Created < cutoff))
            {
                try
                {
                    await client.Containers.RemoveContainerAsync(
                        c.ID, new ContainerRemoveParameters { Force = true }, ct);
                }
                catch { /* already gone */ }
            }
        }
    }
}