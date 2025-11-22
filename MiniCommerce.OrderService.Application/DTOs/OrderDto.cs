using MiniCommerce.OrderService.Domain.Entities;
using MiniCommerce.OrderService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        public decimal TotalAmount => Items.Sum(i => i.Quantity * i.UnitPrice);
    }
}
