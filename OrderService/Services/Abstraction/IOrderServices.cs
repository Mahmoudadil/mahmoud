using OrderService.Dtos;
using OrderService.Models;

namespace OrderService.Services.Abstraction
{
    public interface IOrderServices
    {
        Task<List<OrderDto>> GetAll();

        Task<OrderDto> Create(string userId, CreateOrderDto dto);

        Task<List<OrderDto>> GetUserOrders(string userId);

        Task<OrderDto?> GetById(int id);
    }
}
