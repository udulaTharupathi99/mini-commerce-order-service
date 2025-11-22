using MiniCommerce.OrderService.Application.DTOs;
using MiniCommerce.OrderService.Domain.Entities;
using MiniCommerce.OrderService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken ct = default);
        Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);
        Task<OrderResponse?> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default);

        Task<List<OrderResponse>> GetByCustomerAsync(Guid customerId, CancellationToken ct);
        Task<OrderResponse?> GetByIdForCustomerAsync(Guid id, Guid customerId, CancellationToken ct);

    }
}
