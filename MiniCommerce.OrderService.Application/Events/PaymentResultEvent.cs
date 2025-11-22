using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.Events
{
    public class PaymentResultEvent
    {
        public Guid OrderId { get; set; }
        public Guid PaymentId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
