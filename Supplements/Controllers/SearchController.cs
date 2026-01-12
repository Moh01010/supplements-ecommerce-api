using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Supplements.Dtos;
using Supplements.Interface;
using System.Threading.Tasks;

namespace Supplements.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SearchController : ControllerBase
    {
        private readonly IProductSearchRepository _searchRepo;

        public SearchController(IProductSearchRepository searchRepo)
        {
            _searchRepo = searchRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            if(string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query is required");

            var products=await _searchRepo.SearchAsync(query);
            var response = products.Select(p => new SearchProductDto
            {
                Name = p.Name,
                Brand = p.Brand,
                Price = p.Price,
                Stock = p.Stock,
                Category = p.Categories != null ? p.Categories.Name : null
            });
            return Ok(response);
        }
    }
}
