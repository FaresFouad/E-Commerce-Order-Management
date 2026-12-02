namespace E_CommerceManagementSystem.DTOs
{
    public class CartDto
    {
        public int customerId { get; set; }
        public List<CartItemDto> Items { get; set; }
    }
}
