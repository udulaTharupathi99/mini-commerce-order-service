using Microsoft.EntityFrameworkCore;
using MiniCommerce.OrderService.Domain.Entities;
using MiniCommerce.OrderService.Domain.Interfaces;
using MiniCommerce.OrderService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _db;
        public OrderRepository(OrderDbContext db) => _db = db;

        public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct = default)
            => await _db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync(ct);

        public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Orders.Include(o => o.Items)
                               .FirstOrDefaultAsync(o => o.Id == id, ct);

        public async Task AddAsync(Order order, CancellationToken ct = default)
            => await _db.Orders.AddAsync(order, ct);

        public async Task UpdateAsync(Order order, CancellationToken ct = default)
            => _db.Orders.Update(order);

        public async Task SaveChangesAsync(CancellationToken ct = default)
            => await _db.SaveChangesAsync(ct);


        //Get all orders for a customer
        public async Task<List<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default)
            => await _db.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync(ct);

        //Get a specific order that belongs to this customer
        public async Task<Order?> GetByIdForCustomerAsync(Guid id, Guid customerId, CancellationToken ct = default)
            => await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == customerId, ct);
    }
}
