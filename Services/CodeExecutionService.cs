using Docker.DotNet;
using Docker.DotNet.Models;
using Webcompiler.Models;
using Webcompiler.Repositories;

namespace Webcompiler.Services
{
    public class CodeExecutionService : ICodeExecutionService
    {
        public const string ImageName = "student-image";
        public const string LabelKey = "app";
        public const string LabelValue = "webcompiler";

        private const int TimeoutSeconds = 30;
        private const int MaxOutputChars = 10_000;
        private const int MaxCodeChars = 50_000;

        private static readonly SemaphoreSlim Gate = new(4);

        private readonly IContainersRepository _containers;
        private readonly ICodeRepository _codeRepo;
        private readonly ILogger<CodeExecutionService> _logger;

        public CodeExecutionService(
            IContainersRepository containers,
            ICodeRepository codeRepo,
            ILogger<CodeExecutionService> logger)
        {
            _containers = containers;
            _codeRepo = codeRepo;
            _logger = logger;
        }

        private sealed record Attempt(
            string ContainerId, string ContainerName, long ExitCode,
            string Stdout, string Stderr, bool TimedOut);

        public async Task<ExecutionResult> RunAsync(int studentId, string code, string language)
        {
            language = (language ?? "").Trim().ToLowerInvariant();
            if (language != "python" && language != "csharp")
                return new ExecutionResult("Unsupported language.", false, false);
            if (string.IsNullOrWhiteSpace(code))
                return new ExecutionResult("Nothing to run.", false, false);
            if (code.Length > MaxCodeChars)
                return new ExecutionResult("Code is too long.", false, false);

            await Gate.WaitAsync();
            try
            {
                var isPython = language == "python";
                var sessionPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(sessionPath);

                try
                {
                    var hostFile = Path.Combine(sessionPath, isPython ? "script.py" : "Program.cs");
                    await File.WriteAllTextAsync(hostFile, code);

                    var cmd = isPython
                        ? new[] { "python3", "/lab/script.py" }
                        : new[] { "dotnet", "run", "--no-restore" };
                    var target = isPython ? "/lab/script.py" : "/lab/Program.cs";

                    using var client = new DockerClientConfiguration().CreateClient();

                    var attempt = await RunAttemptAsync(client, studentId, cmd, hostFile, target);

                    // same single retry as before: failed with no output at all
                    if (!attempt.TimedOut && attempt.ExitCode != 0
                        && attempt.Stdout.Length == 0 && attempt.Stderr.Length == 0)
                    {
                        attempt = await RunAttemptAsync(client, studentId, cmd, hostFile, target);
                    }

                    var (output, success) = BuildOutput(attempt);
                    await SaveRunAsync(studentId, code, language, attempt, output, success);

                    var display = string.IsNullOrWhiteSpace(output) ? "Execution complete (no output)." : output;
                    return new ExecutionResult(display, success, attempt.TimedOut);
                }
                finally
                {
                    if (Directory.Exists(sessionPath)) Directory.Delete(sessionPath, true);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Code execution failed for student {StudentId}", studentId);
                return new ExecutionResult("The compiler is temporarily unavailable. Please try again.", false, false);
            }
            finally
            {
                Gate.Release();
            }
        }

        private async Task<Attempt> RunAttemptAsync(
            DockerClient client, int studentId, string[] cmd, string hostFile, string target)
        {
            var name = $"lab-{studentId}-{Guid.NewGuid().ToString("N")[..8]}";
            string? id = null;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(TimeoutSeconds));

            try
            {
                var created = await client.Containers.CreateContainerAsync(new CreateContainerParameters
                {
                    Image = ImageName,
                    Name = name,
                    Cmd = cmd,
                    NetworkDisabled = true,
                    Labels = new Dictionary<string, string> { [LabelKey] = LabelValue },
                    HostConfig = new HostConfig
                    {
                        Memory = 128 * 1024 * 1024,
                        CPUCount = 1,
                        Binds = new List<string> { $"{hostFile}:{target}" }
                    }
                }, cts.Token);
                id = created.ID;

                await client.Containers.StartContainerAsync(id, null, cts.Token);
                var wait = await client.Containers.WaitContainerAsync(id, cts.Token);

                using var logs = await client.Containers.GetContainerLogsAsync(
                    id, false,
                    new ContainerLogsParameters { ShowStdout = true, ShowStderr = true },
                    CancellationToken.None);
                var (stdout, stderr) = await logs.ReadOutputToEndAsync(CancellationToken.None);

                return new Attempt(id, name, wait.StatusCode, stdout, stderr, false);
            }
            catch (OperationCanceledException)
            {
                return new Attempt(id ?? name, name, -1, "", "", true);
            }
            finally
            {
                if (id != null)
                {
                    try
                    {
                        await client.Containers.RemoveContainerAsync(
                            id, new ContainerRemoveParameters { Force = true });
                    }
                    catch { /* already gone */ }
                }
            }
        }

        private static (string Output, bool Success) BuildOutput(Attempt a)
        {
            if (a.TimedOut)
                return ($"Execution timed out: your code took longer than {TimeoutSeconds} seconds.", false);

            string output;
            if (a.ExitCode != 0 && a.Stderr.Length > 0)
                output = "ERROR:\n" + a.Stderr;
            else
                output = a.Stdout + (a.Stderr.Length > 0 ? "\n" + a.Stderr : "");

            if (output.Length > MaxOutputChars)
                output = output[..MaxOutputChars] + "\n... output truncated";

            return (output, a.ExitCode == 0);
        }

        private async Task SaveRunAsync(
            int studentId, string code, string language, Attempt a, string output, bool success)
        {
            try
            {
                await _containers.CreateContainerAsync(new ContainerData
                {
                    ContainerID = a.ContainerId,
                    ContainerName = a.ContainerName,
                    StudentID = studentId
                });

                await _codeRepo.AddCodeExecutionDataAsync(new CodeExecData
                {
                    Name = $"{language} run",
                    ContainerID = a.ContainerId,
                    StudentID = studentId,
                    Language = language,
                    Code = code,
                    Output = output,
                    Success = success
                });
            }
            catch (Exception ex)
            {
                // a failed log write must not hide the student's result
                _logger.LogError(ex, "Could not save run for student {StudentId}", studentId);
            }
        }

        public async Task<ClusterStatus> GetClusterStatusAsync()
        {
            try
            {
                using var client = new DockerClientConfiguration().CreateClient();
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

                await client.System.PingAsync(cts.Token);

                try
                {
                    await client.Images.InspectImageAsync(ImageName, cts.Token);
                }
                catch (DockerApiException)
                {
                    return new ClusterStatus(true, false, $"Docker is running but image '{ImageName}' was not found.");
                }

                return new ClusterStatus(true, true, "Operational");
            }
            catch
            {
                return new ClusterStatus(false, false, "Docker is unreachable.");
            }
        }
    }
}