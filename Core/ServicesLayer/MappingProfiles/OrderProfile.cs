using AutoMapper;
using DomainLayer.Models.OrderModels;
using Shared.DTOS.IdentityDtos;
using Shared.DTOS.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderAddress>().ReverseMap();

            CreateMap<Order, OrderToReturnDto>()
                .ForMember(dest=>dest.DeliveryMethod,opt=>opt.MapFrom(src=>src.DeliveryMethod.ShortName))
                .ForMember(dest=>dest.OrderStatus,opt=>opt.MapFrom(src=>src.OrderStatus.ToString()));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<OrderItemPictureUrlResolver>());

            CreateMap<DeliveryMethod, DeliveryMethodDto>();

        }
    }
}
