using OrderService.Enums;

namespace OrderService.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public decimal TotalPrice { get; set; }

        public OrderStatus OrderStatus { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}
