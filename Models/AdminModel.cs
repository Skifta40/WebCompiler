using System.Collections.Generic;

namespace Webcompiler.Models
{

    public class AdminModel
    {
        public List<CodeExecData> Code { get; set; }
        public List<ContainerData> Container { get; set; }
        public List<Students> Student { get; set; }
    }
}
