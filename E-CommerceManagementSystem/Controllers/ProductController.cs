using E_CommerceData;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet("GetAllProducts")]

        public IActionResult GetAllProduct()
        {
            using E_CommerceContext context = new E_CommerceContext();
            var products = context.Products.Select(p => new DTOs.ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();
            return Ok(products);
        }

        [HttpGet("GetProductById/{id}")]
    public IActionResult GetProductById(int id)
    {
        using E_CommerceContext context = new E_CommerceContext();
        var product = context.Products.Where(p => p.Id == id).Select(p => new DTOs.ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        }).FirstOrDefault();
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

        [HttpGet("GetProductsByName/{name}")]
    public IActionResult GetProductsByName(string name)
    {
        using E_CommerceContext context = new E_CommerceContext();
        var products = context.Products.Where(p => p.Name.ToLower() == name.ToLower()).Select(p => new DTOs.ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        }).ToList();
        return Ok(products);
    }

        [HttpGet("GetProductsByCategory/{category}")]
    public IActionResult GetProductsByCategory(string category)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var products = context.Products.Where(p => p.Category.Name.ToLower() == category.ToLower()).Select(p => new DTOs.ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();
            return Ok(products);
        }
        [HttpGet("GetAvailableProducts")]
    public IActionResult GetAvailableProducts()
        {
            using E_CommerceContext context = new E_CommerceContext();
            var products = context.Products.Where(p => p.IsAvailable).Select(p => new DTOs.ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();
            return Ok(products);
        }
    }
}
