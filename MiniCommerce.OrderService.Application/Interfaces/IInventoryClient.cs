using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.Interfaces
{
    public interface IInventoryClient
    {
        Task<(bool Available, string Message)> CheckStockAsync(Guid productId, int quantity);
    }
}
