using System.ComponentModel.DataAnnotations;

namespace Supplements.Dtos
{
    public class UpdateProductDto
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public string Usage { get; set; }
        public string Warnings { get; set; }
        public int CategoryId { get; set; }
    }
}
