namespace Webcompiler.Models
{
    public class IndexViewModel
    {
        public string section  { get; set; } = string.Empty;
        public Students student { get; set; }
        public CodeExecData execData { get; set; }
        public ContainerData containerData { get; set; }
        public AdminModel admin { get; set; }
        public LoginViewModel login { get; set; }
    }
}
