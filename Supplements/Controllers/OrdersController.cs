using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Supplements.Dtos;
using Supplements.Interface;
using Supplements.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Supplements.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAddressRepository _addressRepo;

        public OrdersController(IOrderRepository orderRepository, IProductRepository productRepository, IAddressRepository addressRepo)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _addressRepo = addressRepo;
        }

        [HttpGet("cart")]
        public async Task<IActionResult> GetCart()
        {
            var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart=await _orderRepository.GetOrCreateCartAsync(userId);

            var response = new CartResponseDto
            {
                OrderId = cart.Id,
                TotalPrice = cart.TotalPrice,
                Status = cart.Status,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    ItemId = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Products.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
            return Ok(response);
        }
        [HttpPost("cart")]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _orderRepository.GetOrCreateCartAsync(userId);

            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
                return NotFound("Product not found");

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                var item = new OrderItems
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price,
                    OrderId=cart.Id,
                };
                await _orderRepository.AddItemAsync(item);
            }
            cart.TotalPrice=cart.Items.Sum(i => i.Quantity*i.UnitPrice);
            await _orderRepository.SaveChangesAsync();
            return Ok("Item added to cart");
        }
        [HttpDelete("cart/{itemId}")]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart=await _orderRepository.GetOrCreateCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i=>i.Id==itemId);
            if (item == null) return NotFound();

            await _orderRepository.RemoveItemAsync(item);
            cart.Items.Remove(item);
            cart.TotalPrice = cart.Items.Any()? cart.Items.Sum(i => i.Quantity * i.UnitPrice): 0;
            await _orderRepository.SaveChangesAsync();
            return Ok("Item removed from cart");
        }
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            var validAddress =
                await _addressRepo.AddressBelongsToUserAsync(dto.AddressId, userId);

            if (!validAddress)
                return BadRequest("Invalid address");

            var cart = await _orderRepository.GetOrCreateCartAsync(userId);

            if (!cart.Items.Any())
                return BadRequest("Cart is empty");

            
            foreach (var item in cart.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product.Stock < item.Quantity)
                    return BadRequest($"Not enough stock for {product.Name}");
            }

            
            foreach (var item in cart.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                product.Stock -= item.Quantity;
            }

            
            cart.Status = "Paid";
            cart.PaymentMethod = dto.PaymentMethod;
            cart.AddressId = dto.AddressId;
            cart.CreatedAt = DateTime.UtcNow;

            await _orderRepository.SaveChangesAsync();

            return Ok("Order placed successfully");
        }


        [HttpGet("MyOrders")]
        public async Task<IActionResult> MyOrders()
        {
            var userId=User.FindFirstValue(ClaimTypes.NameIdentifier) ;
            var orders = await _orderRepository.GetUserOrdersAsync(userId);

            var response = orders.Select(o => new OrderResponseDto
            {
                OrderId = o.Id,
                TotalPrice = o.TotalPrice,
                Status = o.Status,
                PaymentMethod = o.PaymentMethod,
                CreatedAt = o.CreatedAt,
                Items = o.Items.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Products.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            });
            return Ok(response);
        }
        [HttpDelete("cart/{itemId}/DecreaseItem")]
        public async Task<IActionResult> DecreaseItem(int itemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _orderRepository.GetOrCreateCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                return NotFound();
            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
            }
            else
            {
                await _orderRepository.RemoveItemAsync(item);
                cart.Items.Remove(item);
            }
            cart.TotalPrice = cart.Items.Any()? cart.Items.Sum(i => i.Quantity * i.UnitPrice): 0;
            await _orderRepository.SaveChangesAsync();
            return Ok("Cart updated successfully");
        }
        [HttpPost("cart/{itemId}/increase")]
        public async Task<IActionResult> IncreaseItem(int itemId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _orderRepository.GetOrCreateCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                return NotFound();
            item.Quantity += 1;
            cart.TotalPrice = cart.Items.Sum(i => i.Quantity * i.UnitPrice);

            await _orderRepository.SaveChangesAsync();

            return Ok("Quantity increased ");
        }
    }
}
