using Grpc.Core;
using Grpc.Net.Client;
using MiniCommerce.OrderService.Application.Interfaces;
using MiniCommerce.OrderService.Infrastructure.GrpcContracts;

namespace MiniCommerce.OrderService.Infrastructure.GrpcClients
{
    public class InventoryGrpcClient : IInventoryClient
    {
        private readonly InventoryGrpc.InventoryGrpcClient _client;

        public InventoryGrpcClient(string inventoryGrpcUrl)
        {
            // ✅ Ignore SSL cert validation (for local dev)
            var httpHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            var channel = GrpcChannel.ForAddress(inventoryGrpcUrl, new GrpcChannelOptions
            {
                HttpHandler = httpHandler
            });

            _client = new InventoryGrpc.InventoryGrpcClient(channel);
        }

        public async Task<(bool Available, string Message)> CheckStockAsync(Guid productId, int quantity)
        {
            try
            {
                var request = new StockRequest
                {
                    ProductId = productId.ToString(),
                    Quantity = quantity
                };

                var reply = await _client.CheckStockAsync(request);
                return (reply.Available, reply.Message);
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.Unavailable)
            {
                // gRPC service unreachable (e.g., Inventory down)
                return (false, "Inventory service unavailable. Please try again later.");
            }
            catch (RpcException ex)
            {
                // Other gRPC-level errors
                return (false, $"Inventory check failed: {ex.Status.Detail}");
            }
            catch (HttpRequestException)
            {
                // Network-level errors (e.g., DNS, connection)
                return (false, "Network error contacting inventory service.");
            }
            catch (Exception ex)
            {
                // Catch-all fallback
                return (false, $"Unexpected error: {ex.Message}");
            }
        }
    }
}
