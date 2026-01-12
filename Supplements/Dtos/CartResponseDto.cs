namespace Supplements.Dtos
{
    public class CartResponseDto
    {
        public int OrderId { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public List<CartItemDto> Items { get; set; }
    }
}
