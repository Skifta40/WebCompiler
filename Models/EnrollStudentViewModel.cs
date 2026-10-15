using System.ComponentModel.DataAnnotations;

namespace Webcompiler.Models
{
    public class EnrollStudentViewModel
    {
        [Required(ErrorMessage = "Name is required."), StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required."), EmailAddress(ErrorMessage = "Enter a valid email."), StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is required."), StringLength(100)]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required."), MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;

    }
}
