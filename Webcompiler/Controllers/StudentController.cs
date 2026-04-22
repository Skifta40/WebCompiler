using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Webcompiler.Controllers
{
    public class StudentController : Controller
    {
        public async Task<string> ExecuteCode(string code, string language)
        {
            string sessionPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(sessionPath);

            var client = new DockerClientConfiguration().CreateClient();
            string containerName = $"lab-session-{Guid.NewGuid().ToString().Substring(0, 8)}";
            string finalOutput = "";
            int retryCount = 0;
            const int maxRetries = 1;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

            try
            {
                string fileName = language == "python" ? "script.py" : "Program.cs";
                string hostFilePath = Path.Combine(sessionPath, fileName);
                await System.IO.File.WriteAllTextAsync(hostFilePath, code);

                while (retryCount <= maxRetries)
                {
                    var command = language == "python" ? new[] { "python3", "/lab/script.py" } : new[] { "dotnet", "run", "--no-restore" };
                    var containerTarget = language == "python" ? "/lab/script.py" : "/lab/Program.cs";

                    try
                    {
                        var createResponse = await client.Containers.CreateContainerAsync(new CreateContainerParameters
                        {
                            Image = "student-image",
                            Name = containerName,
                            Cmd = command,
                            NetworkDisabled = true,
                            HostConfig = new HostConfig
                            {
                                Memory = 128 * 1024 * 1024,
                                CPUCount = 1,
                                Binds = new List<string> { $"{hostFilePath}:{containerTarget}" }
                            }
                        }, cts.Token);

                        await client.Containers.StartContainerAsync(createResponse.ID, null, cts.Token);

                        var logParams = new ContainerLogsParameters { ShowStdout = true, ShowStderr = true, Follow = true };

                        using var stream = await client.Containers.GetContainerLogsAsync(createResponse.ID, false, logParams, cts.Token);
                        var (stdout, stderr) = await stream.ReadOutputToEndAsync(cts.Token);

                        var inspect = await client.Containers.InspectContainerAsync(createResponse.ID, cts.Token);

                        if (inspect.State.ExitCode != 0 && string.IsNullOrEmpty(stdout) && string.IsNullOrEmpty(stderr) && retryCount < maxRetries)
                        {
                            retryCount++;
                            continue;
                        }

                        finalOutput = !string.IsNullOrEmpty(stderr) ? $"ERROR:\n{stderr}" : stdout;
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        return "Execution Timed Out: Your code took longer than 10 seconds to run.";
                    }
                }

                return string.IsNullOrWhiteSpace(finalOutput) ? "Execution complete (no output)." : finalOutput;
            }
            finally
            {
                if (Directory.Exists(sessionPath)) Directory.Delete(sessionPath, true);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CleanupAllContainers()
        {
            var client = new DockerClientConfiguration().CreateClient();
            var containers = await client.Containers.ListContainersAsync(new ContainersListParameters { All = true });

            foreach (var container in containers)
            {
                if (container.Names.Any(n => n.Contains("lab-session-")))
                {
                    try
                    {
                        await client.Containers.RemoveContainerAsync(container.ID, new ContainerRemoveParameters { Force = true });
                    }
                    catch { /* Container already gone */ }
                }
            }
            return Ok();
        }
    }
}