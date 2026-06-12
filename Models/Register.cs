using System.ComponentModel.DataAnnotations;

namespace CRM.Models
{
    public class Register
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Dropdown: User, Company, Employee
        [Required]
        public string? CompanyName { get; set; }
        [Required]
        public string? Phoneno { get; set; }
    }
}
