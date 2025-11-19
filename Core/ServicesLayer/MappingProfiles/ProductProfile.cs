using AutoMapper;
using DomainLayer.Models.ProductModel;
using Shared.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product,ProductDto>()
                .ForMember(dest=>dest.BrandName, options=>options.MapFrom(src=>src.ProductBrand.Name))
                .ForMember(dest=>dest.TypeName, options=>options.MapFrom(src=>src.ProductType.Name))
                .ForMember(dest=>dest.PictureUrl, options=>options.MapFrom<PictureUrlResolver>());


            CreateMap<ProductType, TypeDto>();
            CreateMap<ProductBrand, BrandDto>();
        }
    }
}
