using Microsoft.AspNetCore.Identity;

namespace CRM.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        // Optional: not necessary if using Identity roles directly
        public string UserType { get; set; } // "User", "Company", "Employee"
                                             //public String? UserId { get; set; }                                  // Foreign key to Company
        public int? CompanyId { get; set; }
        public Company Company { get; set; } // Navigation property
    }
}
