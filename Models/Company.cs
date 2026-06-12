using System.ComponentModel.DataAnnotations;

namespace CRM.Models
{
    public class Company
    {
        public int Id { get; set; } // Primary key
        [Required]
        [StringLength(100)]
        public string? CompanyName { get; set; } // Company name
        public string? Logo { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Email { get; set; }

        public string? eCompany { get; set; }
        public string? Phoneno { get; set; }
        public string? WebsiteURL { get; set; }
        public DateTime? CreatedOn { get; set; }
        public String? CreatedBy { get; set; }

        public DateTime? UpdateOn { get; set; }
        public String? UpdateBy { get; set; }


        public ICollection<ApplicationUser> Users { get; set; }
    }
}
