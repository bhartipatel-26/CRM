using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CRM.Models;


public class Letter
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; } // HTML content

    public int? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    public Company? Company { get; set; }

    public string? CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    public ApplicationUser? User { get; set; } // To access username and email

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
    public DateTime? DatePrint { get; set; }
    public bool? IsPrinted { get; set; } = false;


}