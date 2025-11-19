using DomainLayer.Models.ProductModel;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Specifications.ProductModuleSpecifications
{
    public class ProductCountSpecifications : BaseSpecifications<Product , int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams)
           : base(p => (!queryParams.brandId.HasValue || p.BrandId == queryParams.brandId)
                   && (!queryParams.tybeId.HasValue || p.TypeId == queryParams.tybeId)
                   && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        { 
        }
    }
}
