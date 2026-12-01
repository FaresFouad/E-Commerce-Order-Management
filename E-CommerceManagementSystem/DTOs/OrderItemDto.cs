namespace E_CommerceManagementSystem.DTOs
{
    public class OrderItemDto
    {
        public int id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
