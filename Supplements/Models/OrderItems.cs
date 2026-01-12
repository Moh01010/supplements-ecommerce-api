using System.ComponentModel.DataAnnotations.Schema;

namespace Supplements.Models
{
    public class OrderItems
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        [ForeignKey("Orders")]
        public int OrderId { get; set; }
        public virtual Orders? Orders { get; set; }
        [ForeignKey("Products")]
        public int ProductId { get; set; }
        public virtual Products? Products { get; set; }
    }
}
