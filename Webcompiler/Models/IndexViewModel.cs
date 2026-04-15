namespace Webcompiler.Models
{
    public class IndexViewModel
    {
        public List<Students> students { get; set; }
        public List<SectionViewModel> sections { get; set; } 
        public List<ContainerData> containerData { get; set; }
        public List<CodeExecData> codeExecData { get; set; }
        public List<LoginViewModel> loginData { get; set; }
        public List<AdminModel> adminData { get; set; }
    }
}
