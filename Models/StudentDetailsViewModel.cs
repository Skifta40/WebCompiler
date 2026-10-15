namespace Webcompiler.Models
{
    public class StudentDetailsViewModel
    {
        public Students Student { get; set; } = null!;
        public StudentRunStats Stats { get; set; } = new(0, 0, null);
        public List<CodeExecData> Runs { get; set; } = new();

    }
}
