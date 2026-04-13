using System.ComponentModel.DataAnnotations;

namespace Activity3.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a course/category.")]
        [Display(Name = "Course / Category")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(16, 100, ErrorMessage = "Age must be between 16 and 100.")]
        public int? Age { get; set; }
    }
}