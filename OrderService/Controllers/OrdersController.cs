using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Dtos;
using OrderService.Messaging.Producers;
using OrderService.Services.Abstraction;
using System.Security.Claims;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderServices _service;
        private readonly KafkaProducer _kafkaProducer;
        private readonly IConfiguration _config;
        public OrdersController(IOrderServices service, KafkaProducer kafkaProducer, IConfiguration config)
        {
            _service = service;
            _kafkaProducer = kafkaProducer;
            _config = config;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] //
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAll();
            return Ok(orders);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(CreateOrderDto items)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var order = await _service.Create(userId, items);
            
            foreach (var item in items.Items)
            {
                var eventData = System.Text.Json.JsonSerializer.Serialize(new
                {
                    UserId=userId,
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });

                await _kafkaProducer.PublishAsync(_config["Kafka:Topics:OrderPlaced"], eventData);
            }

            return Ok(new { Message = "Order created, processing stock via Kafka...", Order = order });
        }

        [HttpGet("my-orders")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var orders = await _service.GetUserOrders(userId);

            return Ok(orders);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetById(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }
    }
}
