namespace Webcompiler.Services
{
    public record ExecutionResult(string Output, bool Success, bool TimedOut);

    public record ClusterStatus(bool DockerReachable, bool ImagePresent, string Message)
    {
        public bool IsHealthy => DockerReachable && ImagePresent;
    }

    public interface ICodeExecutionService
    {
        Task<ExecutionResult> RunAsync(int studentId, string code, string language);
        Task<ClusterStatus> GetClusterStatusAsync();
    }
}
