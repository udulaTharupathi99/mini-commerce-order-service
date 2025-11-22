using AutoMapper;
using MiniCommerce.OrderService.Application.DTOs;
using MiniCommerce.OrderService.Domain.Entities;

namespace MiniCommerce.OrderService.Application.Mapping
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<Order, OrderResponse>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Items.Sum(i => i.UnitPrice * i.Quantity)));

            CreateMap<OrderItem, OrderItemResponse>();
        }
    }
}
