using E_CommerceData;
using E_CommerceData.Entities;
using E_CommerceManagementSystem.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            var products = context.Products.Include(p => p.Category).Where(p => p.Category.Name.ToLower() == category.ToLower()).Select(p => new DTOs.ProductDto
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
        [HttpPost("AddProduct")]
    public IActionResult AddProduct(CreateProductDto product)
        {
            using E_CommerceContext commerceContext = new E_CommerceContext();
            Product product1 = new Product
            {
                Name = product.Name,
                Description = product.Description,
                IsAvailable = product.IsAvailable,
                CategoryId = product.CategoryId,
                Price = product.Price,
                StockQuantity = product.StockQuantity

            };
            commerceContext.Products.Add(product1);
            commerceContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("UpdateProduct/{id}")]
    public IActionResult UpdateProduct(UpdateProductDto updateProduct, int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Product? product = context.Products.FirstOrDefault(p=>p.Id == id);
            if(product == null)
            {
                return NotFound();
            }
            product.Name = updateProduct.Name;
            product.Description = updateProduct.Description;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.IsAvailable = updateProduct.IsAvailable;
            context.SaveChanges();
            return Ok("Updated Successfully");

        }
        [HttpDelete("DeleteProduct/{id}")]
    public IActionResult DeleteProduct(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Product? product = context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            context.Products.Remove(product);
            context.SaveChanges();
            return NotFound();

        }
    }
}
