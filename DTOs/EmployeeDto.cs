using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.DTOs
{
    public class EmployeeDto
    {
        [Required]
        public string Name { get; set;  }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Department {  get; set; }

    }
}
