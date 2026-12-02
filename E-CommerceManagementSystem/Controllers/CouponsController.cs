using E_CommerceData;
using E_CommerceData.Entities;
using E_CommerceManagementSystem.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponsController : ControllerBase
    {
        [HttpGet("GetAllCoupons")]
        public IActionResult GetAllCoupons()
        {
            using E_CommerceContext context = new E_CommerceContext();
            List<CouponDto> coupons = context.Coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                ExpiryDate = c.ExpiryDate,
                IsActive = c.IsActive
            }).ToList();
            return Ok(coupons);
        }
        [HttpGet("GetCouponById/{id}")]
        public IActionResult GetCouponById(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            CouponDto? coupon = context.Coupons.Where(c => c.Id == id).Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                ExpiryDate = c.ExpiryDate,
                IsActive = c.IsActive
            }).FirstOrDefault();
            if (coupon == null)
            {
                return NotFound();
            }
            return Ok(coupon);
        }
        [HttpPost("AddCoupon")]
        public IActionResult AddCoupon(CreateCoupon createCoupon)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Coupon coupon = new Coupon
            {
                Code = createCoupon.Code,
                DiscountPercentage = createCoupon.DiscountPercentage,
                ExpiryDate = createCoupon.ExpiryDate,
                IsActive = createCoupon.IsActive
            };
            context.Coupons.Add(coupon);
            context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("UpdateCoupon/{id}")]
        public IActionResult UpdateCoupon(int id, CreateCoupon createCoupon)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Coupon? coupon = context.Coupons.FirstOrDefault(c => c.Id == id);
            if (coupon == null)
            {
                return NotFound();
            }
            coupon.Code = createCoupon.Code;
            coupon.DiscountPercentage = createCoupon.DiscountPercentage;
            coupon.ExpiryDate = createCoupon.ExpiryDate;
            coupon.IsActive = createCoupon.IsActive;
            context.SaveChanges();
            return Ok(coupon);
        }
        [HttpDelete("DeleteCoupon/{id}")]
        public IActionResult DeleteCoupon(int id)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Coupon? coupon = context.Coupons.FirstOrDefault(c => c.Id == id);
            if (coupon == null)
            {
                return NotFound();
            }
            var ordersWithCoupon = context.Orders.Where(o => o.CouponId == id).ToList();
            if(ordersWithCoupon.Count > 0)
            {
                return BadRequest("Cannot delete coupon as it is associated with existing orders.");
            }
            context.Coupons.Remove(coupon);
            context.SaveChanges();
            return Ok("Deleted Successfully");
        }
        [HttpGet("ValidateCoupon/{code}")]
        public IActionResult ValidateCoupon(string code)
        {
            using E_CommerceContext context = new E_CommerceContext();
            Coupon? coupon = context.Coupons.FirstOrDefault(c => c.Code == code); //assuming coupon codes are unique
            if (coupon == null)
            {
                return NotFound("Coupon not found.");
            }
            if(!coupon.IsActive)
            {
                return BadRequest("Coupon is not active.");
            }
            if(coupon.ExpiryDate < DateTime.Now)
            {
                return BadRequest("Coupon has expired.");
            }
            ValidCouponDto validCoupon = new ValidCouponDto
            {
                Code = coupon.Code,
                DiscountPercentage = coupon.DiscountPercentage,
                IsActive = true
            };
            return Ok(validCoupon);
        }

    }
}
