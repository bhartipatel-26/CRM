using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CRM.Models
{
    public class Employeedetail
    {
        public int Id { get; set; }
        public String? UserId { get; set; }

        [ForeignKey("UserId")]
        [ValidateNever]
        public virtual ApplicationUser ApplicationUser { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public String? Mobileno { get; set; }
        public String? Email { get; set; }
        public String? City { get; set; }
        public String? Countary { get; set; }
        public String? State { get; set; }
        public String? ZipCode { get; set; }
        public String? Createdby { get; set; }
        public String? Createdon { get; set; }
        public String? Updatedby { get; set; }
        public String? Updatedon { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


    }
}
