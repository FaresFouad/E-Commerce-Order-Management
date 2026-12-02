using E_CommerceData;
using E_CommerceData.Entities;
using E_CommerceManagementSystem.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        [HttpGet("GetCart/{customerId}")]
        public IActionResult GetCart(int customerId)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var customer = context.Customers.Include(c => c.Cart).ThenInclude(c => c.Items).ThenInclude(i => i.Product).FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }
            var cart = context.Carts.Where(c => c.CustomerId == customerId).Select(c => new CartDto
            {
                customerId = c.CustomerId,
                Items = c.Items.Select(ci => new CartItemDto
                {
                    Id = ci.Id,
                    Quantity = ci.Quantity,
                    Product = new ProductDto
                    {
                        Id = ci.ProductId,
                        Name = ci.Product.Name,
                        Price = ci.Product.Price
                    }
                }).ToList()
            }).FirstOrDefault();
            if(cart == null)
            {
                return BadRequest("This customer does not have a cart.");
            }

            return Ok(cart);
        }
        [HttpGet("GetCartTotal/{customerId}")]
        public IActionResult GetCartTotal(int customerId)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var customer = context.Customers.Include(c => c.Cart).ThenInclude(c => c.Items).ThenInclude(i => i.Product).FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }
            if(customer.Cart == null)
            {
                return BadRequest("This customer does not have a cart.");
            }
            var total = customer.Cart.Items.Sum(i => i.Quantity * i.Product.Price);
            return Ok(total);
        }
        [HttpPost("AddToCart/{customerId}")]
        public IActionResult AddToCart(int customerId, [FromBody] int productId)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var customer = context.Customers.Include(c => c.Cart).ThenInclude(c => c.Items).FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }
            if(customer.Cart == null)
            {
                customer.Cart = new Cart { CustomerId = customerId };
            }
            var cartitem = customer.Cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if(cartitem != null)
            {
                cartitem.Quantity += 1;
            }
            else
            {
                var product = context.Products.FirstOrDefault(p => p.Id == productId);
                if (product == null)
                {
                    return NotFound("Product not found.");
                }
                customer.Cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    Quantity = 1,
                    CartId = customer.Id
                });
            }
            context.SaveChanges();
            return Ok("Product added to cart.");
        }
        [HttpDelete("ClearCart/{customerId}")]
        public IActionResult ClearCart(int customerId)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var customer = context.Customers.Include(c => c.Cart).ThenInclude(c => c.Items).FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                return NotFound("Customer not found.");
            }
            if(customer.Cart == null)
            {
                return BadRequest("Customer does not have a cart.");
            }
            var cartItems = customer.Cart.Items.ToList();
            foreach (var item in cartItems)
            {
                context.CartItems.Remove(item);
            }
            context.SaveChanges();
            return NoContent();
        }
        [HttpPatch("UpdateCartItemQuantity/{CartitemId}")]
        public IActionResult UpdateCartItemQuantity(int cartItemId, [FromBody] int quantity)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var cartItem = context.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem == null)
            {
                return NotFound("Cart item not found.");
            }
            if (quantity < 1)
            {
                return BadRequest("Quantity must be at least 1.");
            }
            cartItem.Quantity = quantity;
            context.SaveChanges();
            return Ok("Cart item quantity updated.");
        }
        [HttpDelete("RemoveCartItem/{productId}")]
        public IActionResult RemoveCartItem(int productId)
        {
            using E_CommerceContext context = new E_CommerceContext();
            var cartItem = context.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (cartItem == null)
            {
                return NotFound("Product not in cart.");
            }
            context.CartItems.Remove(cartItem);
            context.SaveChanges();
            return NoContent();

        }
    }
}
