using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supplements.Dtos;
using Supplements.Interface;
using Supplements.Models;
using System.Threading.Tasks;

namespace Supplements.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet("GetAl")]
        public async Task<IActionResult> GetAl()
        {
            var product= await _productRepository.GetAllAsync();
            var resulte = product.Select(p => new
            {
                p.Id,
                p.Name,
                p.Brand,
                p.Price,
                p.Stock,
                p.ExpiryDate,
                Category =p.Categories!=null?p.Categories.Name:null
            });
            return Ok(resulte);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product=await _productRepository.GetByIdAsync(id);
            if (product==null) 
                return NotFound();
            return Ok(new
            {
                product.Id,
                product.Name,
                product.Brand,
                product.Price,
                product.Stock,
                product.ExpiryDate,
                product.Description,
                product.Ingredients,
                product.Usage,
                product.Warnings,
                Category = product.Categories?.Name
            });
        }
        [Authorize(Roles ="Admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            if(dto.Stock<0)
                return BadRequest("Stock cannot be negative");

            var product = new Products
            {
                Name = dto.Name,
                Brand = dto.Brand,
                Price = dto.Price,
                Stock = dto.Stock,
                ExpiryDate = dto.ExpiryDate,
                Description = dto.Description,
                Ingredients = dto.Ingredients,
                Usage = dto.Usage,
                Warnings = dto.Warnings,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow
            };
            await _productRepository.AddAcync(product);
            await _productRepository.SaveChangesAsync();
            return Ok("Product created successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id,UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            if (dto.Stock < 0)
                return BadRequest("Stock cannot be negative");

            product.Name = dto.Name;
            product.Brand = dto.Brand;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.ExpiryDate = dto.ExpiryDate;
            product.Description = dto.Description;
            product.Ingredients = dto.Ingredients;
            product.Usage = dto.Usage;
            product.Warnings = dto.Warnings;
            product.CategoryId = dto.CategoryId;

            await _productRepository.UpdateAcync(product);
            await _productRepository.SaveChangesAsync();
            return Ok("Product updated successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product= await _productRepository.GetByIdAsync(id);
            if(product == null)
                return NotFound();
            await _productRepository.DeleteAcync(product);
            await _productRepository.SaveChangesAsync();
            return Ok("Product deleted successfully");
        }
    }
}
