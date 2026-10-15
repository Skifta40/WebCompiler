using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Webcompiler.Models
{
    public class AssessmentFormViewModel
    {
        public int? AssessmentID { get; set; }
        public AssessmentType Type { get; set; }

        [Required(ErrorMessage = "Title is required."), StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required."), StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose a course.")]
        public string Course { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Max score must be between 1 and 1000.")]
        public int MaxScore { get; set; } = 100;

        public DateTime? DueAt { get; set; }

        [BindNever, ValidateNever] public bool Locked { get; set; }
        [BindNever, ValidateNever] public List<string> AvailableCourses { get; set; } = new();
    }
}
