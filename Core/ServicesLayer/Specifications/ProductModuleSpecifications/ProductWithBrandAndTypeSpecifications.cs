using DomainLayer.Models.ProductModel;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Specifications.ProductModuleSpecifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product,int>
    {

        //Get All Product With Types And Brands
        public ProductWithBrandAndTypeSpecifications(ProductQueryParams queryParams)
            : base(p => (!queryParams.brandId.HasValue || p.BrandId == queryParams.brandId)
                    && (!queryParams.tybeId.HasValue || p.TypeId == queryParams.tybeId)
                    && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {//Where(p=>p.BrandId==brandId && TypeId == typeId && p.Name.Contains("chicken"))
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

            switch (queryParams.sortingOptions)
            {
                case ProductSortingOptions.NameAsc: AddOrderBY(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc: AddOrederByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc: AddOrderBY(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc: AddOrederByDescending(p => p.Price);
                    break;

                default:
                    break;
            }



            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }

        //Get Product By Id With Types And Brands
        public ProductWithBrandAndTypeSpecifications(int id) : base(p=>p.Id==id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }

    }
}
