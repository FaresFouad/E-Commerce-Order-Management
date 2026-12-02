using Microsoft.AspNetCore.Mvc;
using E_CommerceData;
using E_CommerceManagementSystem.DTOs;
using E_CommerceData.Entities;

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
        [HttpPost("AddCategory")]
        public IActionResult AddCategory(CreateCategoryDto createCategory)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Category category = new Category
            {
                Name = createCategory.Name,
                Description = createCategory.Description
            };
            context.Categories.Add(category);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("UpdateCategory/{id}")]
        public IActionResult UpdateCategory(int id, CreateCategoryDto updateCategory)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Category? category = context.Categories.FirstOrDefault(c => c.Id == id);
            if(category == null)
            {
                return NotFound();
            }
            category.Name = updateCategory.Name;
            category.Description = updateCategory.Description;
            context.SaveChanges();
            return Ok("Updated");
        }
        [HttpDelete("DeleteCategory/{id}")]
        public IActionResult DeleteCategory(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Category? category = context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            context.Categories.Remove(category);
            context.SaveChanges();
            return NotFound();
        }
    }
}
