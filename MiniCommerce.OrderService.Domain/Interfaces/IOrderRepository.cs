using MiniCommerce.OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct = default);
        Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Order order, CancellationToken ct = default);
        Task UpdateAsync(Order order, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);


        Task<List<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default);
        Task<Order?> GetByIdForCustomerAsync(Guid id, Guid customerId, CancellationToken ct = default);
    }
}
