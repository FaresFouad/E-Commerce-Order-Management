using E_CommerceData;
using E_CommerceData.Entities;
using E_CommerceManagementSystem.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet("GetCustomerOrders/{id}")]
        public IActionResult GetCustomerOrders(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Customer customer = context.Customers.FirstOrDefault(c => c.Id == id);
            if(customer == null)
            {
                return NotFound();
            }
            List<OrdersDto> orders = context.Orders.Where(o => o.CustomerId == id).Select(o => new OrdersDto
            {
                id = o.Id,
                OrderDate = o.OrderDate,
                CouponId = o.CouponId,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                orderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    id = oi.Id,
                    ProductId = oi.ProductId,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity

                }).ToList()
            }).ToList();
            return Ok(orders);
        }
        [HttpPatch("CancelOrder/{id}")]
        public IActionResult CancelOrder(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Order order = context.Orders.FirstOrDefault(o => o.Id == id);
            if(order == null)
            {
                return NotFound();
            }
            if(order.Status != 2)//Assuming 1 is Accepted, 2 is Pending, and 3 is Cancelled
            {
                return BadRequest();
            }
            else
            {
                order.Status = 3;
                context.SaveChanges();
                return Ok("Order Cancelled");
            }
        }
        [HttpGet("GetStatus/{id}")]
        public IActionResult GetStatus(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Order order = context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order.Status);
        }
        [HttpGet("GetAllOrders")]
        public IActionResult GetAllOrders()
        {
            using E_CommerceContext context = new E_CommerceContext();
            List<OrdersDto> orders = context.Orders.Select(o => new OrdersDto
            {
                id = o.Id,
                OrderDate = o.OrderDate,
                CouponId = o.CouponId,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                orderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    id = oi.Id,
                    ProductId = oi.ProductId,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity

                }).ToList()
            }).ToList();
            return Ok(orders);
        }
        [HttpGet("GetOrderById/{id}")]
        public IActionResult GetOrderById(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            OrdersDto? order = context.Orders.Where(c => c.Id == id).Select(o => new OrdersDto
            {
                id = o.Id,
                OrderDate = o.OrderDate,
                CouponId = o.CouponId,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                orderItems = o.OrderItems.Select(oi => new OrderItemDto
                {
                    id = oi.Id,
                    ProductId = oi.ProductId,
                    UnitPrice = oi.UnitPrice,
                    Quantity = oi.Quantity

                }).ToList()
            }).FirstOrDefault(); 
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

    }
}
