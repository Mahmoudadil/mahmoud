using OrderService.Enums;

namespace OrderService.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public decimal TotalPrice { get; set; }
        public string OrderStatus { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
