using System.ComponentModel.DataAnnotations.Schema;

namespace Supplements.Models
{
    public class Reviews
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }
        [ForeignKey("Products")]
        public int ProductId { get; set; }
        public virtual Products? Products { get; set; }


    }
}
