
using System.ComponentModel.DataAnnotations;

namespace WorkTrack.API.DTOs
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Employee name is required.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Name must be between 3 and 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        [Range(1, 10000000,
            ErrorMessage = "Invalid salary.")]
        public decimal Salary { get; set; }


    }
}
