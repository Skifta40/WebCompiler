namespace Webcompiler.Models
{
    using System.Collections.Generic;

    public class AdminModel
    {
        public List<CodeExecData> Code { get; set; }
        public List<ContainerData> Container { get; set; }
        public List<Students> Student { get; set; }
    }
}
