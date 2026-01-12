using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supplements.Models;
using Supplements.Interface;
using System.Threading.Tasks;
using Supplements.Dtos;
using Microsoft.AspNetCore.Authorization;
namespace Supplements.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoriesController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryRepo.GetAllAsync();
            var result = categories.Select(c => new { c.Id, c.Name, c.Description });
            return Ok(result);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categories=await _categoryRepo.GetByIdAsync(id);
            if(categories==null)
                return NotFound();
            return Ok(new
            {
                categories.Id,
                categories.Name,
                categories.Description
            });
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var category = new Categories
            {
                Name = dto.Name,
                Description = dto.Description
            };
            await _categoryRepo.AddAsync(category);
            await _categoryRepo.SaveChangesAsync();
            return Ok("Category created successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id,UpdateCategoryDto dto)
        {
            var category=await _categoryRepo.GetByIdAsync(id);
            if(category==null) return NotFound();
            category.Name = dto.Name;
            category.Description = dto.Description;
            await _categoryRepo.UpdateAsync(category);
            await _categoryRepo.SaveChangesAsync();
            return Ok("Category updated successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var category=await _categoryRepo.GetByIdAsync(id);
            if(category==null) return NotFound();
            await _categoryRepo.DeleteAsync(category);
            await _categoryRepo.SaveChangesAsync();
            return Ok("Category deleted successfully");
        }
    }
}
