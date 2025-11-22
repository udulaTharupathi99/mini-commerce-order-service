using AutoMapper;
using MiniCommerce.OrderService.Application.DTOs;
using MiniCommerce.OrderService.Application.Events;
using MiniCommerce.OrderService.Application.Interfaces;
using MiniCommerce.OrderService.Domain.Entities;
using MiniCommerce.OrderService.Domain.Enums;
using MiniCommerce.OrderService.Domain.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IInventoryClient _inventory;
        private readonly IEventPublisher _publisher;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repo, IInventoryClient inventory, IEventPublisher publisher, IMapper mapper)
        {
            _repo = repo;
            _inventory = inventory;
            _publisher = publisher;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var orders = await _repo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<OrderResponse>>(orders);
        }


        public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var order = await _repo.GetByIdAsync(id, ct);
            return order is null ? null : _mapper.Map<OrderResponse>(order);
        }


        public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
        {
            // ✅ Check stock for each item
            foreach (var item in request.Items)
            {
                var (available, message) = await _inventory.CheckStockAsync(item.ProductId, item.Quantity);
                if (!available)
                    throw new InvalidOperationException($"Cannot place order: {message}");
            }

            // ✅ Map to domain entity
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                CreatedAt = DateTime.UtcNow,
                Items = request.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };

            // Save
            await _repo.AddAsync(order, ct);
            await _repo.SaveChangesAsync(ct);

            // ✅ Publish to RabbitMQ
            var eventMsg = new OrderCreatedEvent
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                Items = order.Items.Select(i => new OrderItemEvent
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };
            _publisher.Publish("order.created", eventMsg);

            // ✅ Map to response
            //return new OrderResponse
            //{
            //    Id = order.Id,
            //    CustomerId = order.CustomerId,
            //    CreatedAt = order.CreatedAt,
                
            //    Total = order.Items.Sum(x => x.UnitPrice * x.Quantity),
            //    Items = order.Items.Select(x => new OrderItemResponse
            //    {
            //        ProductId = x.ProductId,
            //        ProductName = x.ProductName,
            //        UnitPrice = x.UnitPrice,
            //        Quantity = x.Quantity
            //    }).ToList()
            //};

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<OrderResponse?> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default)
        {
            var order = await _repo.GetByIdAsync(id, ct);
            if (order is null) return null;

            order.Status = status;
            await _repo.UpdateAsync(order, ct);
            await _repo.SaveChangesAsync(ct);

            if(status == OrderStatus.Cancelled)
            {
                var evt = new OrderCancelledEvent
                {
                    OrderId = order.Id,
                    Reason = "payment Failed",
                    Items = order.Items.Select(i => new OrderItemEvent
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                };

                _publisher.Publish("order.cancelled", evt);
            }

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<List<OrderResponse>> GetByCustomerAsync(Guid customerId, CancellationToken ct)
        {
            var orders = await _repo.GetByCustomerAsync(customerId, ct);
            return _mapper.Map<List<OrderResponse>>(orders);
        }


        public async Task<OrderResponse?> GetByIdForCustomerAsync(Guid id, Guid customerId, CancellationToken ct)
        {
            var order = await _repo.GetByIdForCustomerAsync(id, customerId, ct);
            return order is null ? null : _mapper.Map<OrderResponse>(order);
        }

    }
}
