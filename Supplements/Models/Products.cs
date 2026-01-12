using System.ComponentModel.DataAnnotations.Schema;

namespace Supplements.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Usage { get; set; }
        public string Warnings { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("Categories")]
        public int CategoryId { get; set; }
        public virtual Categories? Categories { get; set; }
        public virtual List<Reviews> Reviews { get; set; } = new List<Reviews>();
        public virtual List<OrderItems> Items { get; set; } = new List<OrderItems>();
    }
}
