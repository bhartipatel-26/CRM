using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CRM.Migrations;

namespace CRM.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public int? CompanyId { get; set; }

        [ForeignKey("CompanyId ")]
        public Company? Company{ get; set; }

        // ✅ Navigation property to ApplicationUser who created the record
        [ForeignKey("CreatedBy")]
        public ApplicationUser? CreatedUser { get; set; }

        // ✅ Optional navigation to ApplicationUser who updated it
        [ForeignKey("UpdatedBy")]
        public ApplicationUser? UpdatedUser { get; set; }

        public string? FlagNote { get; set; }

    }
}