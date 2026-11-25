using Microsoft.AspNetCore.Mvc;
using E_CommerceData;

namespace E_CommerceManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet("GetAllCategories")]
        public IActionResult GetAllCategories()
        {
            using E_CommerceContext context = new E_CommerceContext();
            var categories = context.Categories.Select(c => new DTOs.CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
            return Ok(categories);
        }
        [HttpGet("GetCategoryById/{id}")]
        public IActionResult GetCategoryById(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var category = context.Categories.Where(c => c.Id == id).Select(c => new DTOs.CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }).FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
    }
}
