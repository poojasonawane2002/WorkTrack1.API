using System.ComponentModel.DataAnnotations;

namespace WorkTrack.API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "99999999.99",
     ErrorMessage = "Salary must be greater than zero")]
        public decimal Salary { get; set; }
    }
}