using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM.Models
{
    public class PrintLetter
    {
        [Key]
        public int Id { get; set; }
        public String? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }
        public string? FullName { get; set; }
        public int? CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company? Company { get; set; }

        public string? LetterName { get; set; }
        public string? LetterContent { get; set; }
        public int? LetterTypeId { get; set; }
        public DateTime? DatePrint{ get; set; }
        public bool? IsPrinted{ get;set; }


    }
}
