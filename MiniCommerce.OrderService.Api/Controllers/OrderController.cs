using Microsoft.AspNetCore.Mvc;
using MiniCommerce.OrderService.Application.DTOs;
using MiniCommerce.OrderService.Application.Interfaces;
using MiniCommerce.OrderService.Domain.Enums;

namespace MiniCommerce.OrderService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrderController(IOrderService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
            => Ok(await _service.GetAllAsync(ct));

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var order = await _service.GetByIdAsync(id, ct);
            return order is null ? NotFound() : Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest("Order must have at least one item.");

            var order = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] OrderStatus status, CancellationToken ct)
        {
            var updated = await _service.UpdateStatusAsync(id, status, ct);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(Guid customerId, CancellationToken ct)
        {
            var orders = await _service.GetByCustomerAsync(customerId, ct);

            return Ok(orders);
        }

        [HttpGet("{id}/customer/{customerId}")]
        public async Task<IActionResult> GetOrderForCustomer(Guid id, Guid customerId, CancellationToken ct)
        {
            var order = await _service.GetByIdForCustomerAsync(id, customerId, ct);
            if (order is null)
                return NotFound();

            return Ok(order);
        }


    }
}
