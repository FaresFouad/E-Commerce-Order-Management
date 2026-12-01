namespace E_CommerceManagementSystem.DTOs
{
    public class OrdersDto
    {
        public int id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public int? CouponId { get; set; }
        public List<OrderItemDto> orderItems { get; set; } = new List<OrderItemDto>();
    }
}
