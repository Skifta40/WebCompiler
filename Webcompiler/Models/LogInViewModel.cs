namespace Webcompiler.Models
{
    using System.ComponentModel.DataAnnotations;

    namespace YourApp.Models
    {
        public class LoginViewModel
        {
            [Required(ErrorMessage = "Username is required")]
            public string Name { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }
        }
    }
}
