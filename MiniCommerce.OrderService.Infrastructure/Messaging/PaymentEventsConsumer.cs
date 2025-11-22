using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiniCommerce.OrderService.Application.Events;
using MiniCommerce.OrderService.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniCommerce.OrderService.Infrastructure.Messaging
{
    public class PaymentEventsConsumer : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly string _host = "localhost";

        public PaymentEventsConsumer(IServiceProvider services)
        {
            _services = services;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Task.Run(() => StartConsumer("payment.success", HandlePaymentSuccess), stoppingToken);
            Task.Run(() => StartConsumer("payment.failed", HandlePaymentFailed), stoppingToken);
            return Task.CompletedTask;
        }

        private void StartConsumer(string queue, Func<string, Task> handler)
        {
            var factory = new ConnectionFactory() { HostName = _host };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += async (_, ea) =>
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                await handler(json);
            };

            channel.BasicConsume(queue, autoAck: true, consumer);
        }

        private async Task HandlePaymentSuccess(string json)
        {
            var evt = JsonSerializer.Deserialize<PaymentResultEvent>(json);
            if (evt == null) return;

            using var scope = _services.CreateScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            var order = await orderService.UpdateStatusAsync(evt.OrderId, Domain.Enums.OrderStatus.Paid);
            Console.WriteLine($"✅ Payment Success → Order {evt.OrderId} marked as Completed.");
        }

        private async Task HandlePaymentFailed(string json)
        {
            var evt = JsonSerializer.Deserialize<PaymentResultEvent>(json);
            if (evt == null) return;

            using var scope = _services.CreateScope();
            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            var order = await orderService.UpdateStatusAsync(evt.OrderId, Domain.Enums.OrderStatus.Cancelled);
            Console.WriteLine($"❌ Payment Failed → Order {evt.OrderId} marked as Cancelled.");
        }
    }
}
