using System.ComponentModel.DataAnnotations.Schema;

namespace CRM.Models
{
    public class UserDetail
    {
        public int Id { get; set; }
        public String? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser ApplicationUser { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public String? Profile { get; set; }
        [NotMapped]
        public IFormFile? ProfileImage { get; set; }
        public String? SSN { get; set; }
        public String? Countary { get; set; }

        public String? City { get; set; }
        public String? State { get; set; }
        public String? ZipCode { get; set; }
        public String? Mobileno { get; set; }
        public String? Officeno { get; set; }
        public String? Email { get; set; }
        public DateTime? OrganizationDate { get; set; }
    }
}
