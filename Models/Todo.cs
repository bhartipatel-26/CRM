using System.ComponentModel.DataAnnotations.Schema;

namespace CRM.Models
{
    public class Todo
    {
        public int id { get; set; }
        public String? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser ApplicationUser { get; set; }
        public string Text { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? CompletedAt{ get; set; }

    }
}
