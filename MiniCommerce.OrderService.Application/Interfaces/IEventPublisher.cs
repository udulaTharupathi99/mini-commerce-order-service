using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Application.Interfaces
{
    public interface IEventPublisher
    {
        void Publish<T>(string queueName, T message);
    }
}
