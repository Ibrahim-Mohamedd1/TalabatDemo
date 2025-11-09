using Shared;
using Shared.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer
{
    public interface IProductService
    {
        //GetAllProducts
        Task<PaginatedResult<ProductDto>> GetAllProductAsync(ProductQueryParams queryParams);

        //Get Product By Id
        Task<ProductDto> GetProductByIdAsync(int id);


        //Get All Types
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();

        //Get All Brands
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
