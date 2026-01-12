using System.ComponentModel.DataAnnotations.Schema;

namespace Supplements.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("ApplicationUser")]
        public string UserId { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }
        [ForeignKey("Addresses")]
        public int? AddressId { get; set; }
        public virtual Addresses? Addresses { get; set; }
        public virtual List<OrderItems> Items { get; set; }=new List<OrderItems>();

    }
}
