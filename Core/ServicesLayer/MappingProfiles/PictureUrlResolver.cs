using AutoMapper;
using DomainLayer.Models.ProductModel;
using Microsoft.Extensions.Configuration;
using Shared.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.MappingProfiles
{
    internal class PictureUrlResolver(IConfiguration _configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.PictureUrl)) //Empty
                return string.Empty;

            else
            {
                var url = $"{_configuration.GetSection("Urls")["baseUrl"]}{source.PictureUrl}";
                return url;
            }
        }
    }
}
