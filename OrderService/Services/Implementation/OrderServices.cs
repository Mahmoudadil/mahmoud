using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Dtos;
using OrderService.Models;
using OrderService.Services.Abstraction;

namespace OrderService.Services.Implementation
{
    public class OrderServices : IOrderServices
    {
        private readonly OrderDbContext _context;

        public OrderServices(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> GetAll()
        {
            return await _context.Orders
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    CreatedAt = o.CreatedAt,
                    TotalPrice = o.TotalPrice,
                    OrderStatus = o.OrderStatus.ToString(),
                    Items = o.Items.Select(i => new OrderItemDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<OrderDto> Create(string userId, CreateOrderDto items)
        {
            var order = new Order
            {
                UserId = userId,
                OrderStatus = Enums.OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = items.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            order.TotalPrice = order.Items.Sum(i => i.Price * i.Quantity);

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                OrderStatus = order.OrderStatus.ToString(),
                TotalPrice = order.TotalPrice,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    Price = i.Price,
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                }).ToList()

            };
        }

        public async Task<List<OrderDto>> GetUserOrders(string userId)
        {
            return await _context.Orders
                .Select(e => new OrderDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CreatedAt = e.CreatedAt,
                    TotalPrice = e.TotalPrice,
                    OrderStatus = e.OrderStatus.ToString(),
                    Items = e.Items.Select(i => new OrderItemDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                })
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<OrderDto?> GetById(int id)
        {
            return await _context.Orders
               .Select(e => new OrderDto
               {
                   Id = e.Id,
                   UserId = e.UserId,
                   CreatedAt = e.CreatedAt,
                   TotalPrice = e.TotalPrice,
                   OrderStatus = e.OrderStatus.ToString(),
                   Items = e.Items.Select(i => new OrderItemDto
                   {
                       ProductId = i.ProductId,
                       Quantity = i.Quantity,
                       Price = i.Price
                   }).ToList()
               })
               .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
