namespace E_CommerceManagementSystem.DTOs
{
    public class ValidCouponDto
    {
        public string Code { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool IsActive { get; set; }
    }
}
