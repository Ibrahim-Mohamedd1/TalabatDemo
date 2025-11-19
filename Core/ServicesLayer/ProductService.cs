using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.ProductModel;
using ServiceAbstractionLayer;
using ServicesLayer.Specifications;
using ServicesLayer.Specifications.ProductModuleSpecifications;
using Shared;
using Shared.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer
{
    public class ProductService(IUnitOfWork _unitOfWork , IMapper _mapper) : IProductService
    {
        #region Types And Brands
        public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDto>>(types);
        }
        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var repo = _unitOfWork.GetRepository<ProductBrand, int>();
            var brands = await repo.GetAllAsync();
            var brandsDtos = _mapper.Map<IEnumerable<BrandDto>>(brands);
            return brandsDtos;


        } 
        #endregion

        public async Task<PaginatedResult<ProductDto>> GetAllProductAsync(ProductQueryParams queryParams)
        {;
            var repo = _unitOfWork.GetRepository<Product, int>();
            //Create Object From Specification

            var specs = new ProductWithBrandAndTypeSpecifications(queryParams);//.Include(p=>p.ProdcutType).Include(p=>p.ProductBrand)

            var products = await repo.GetAllAsync(specs);
            var mappedProducts= _mapper.Map<IEnumerable<ProductDto>>(products);

            var countSpecs = new ProductCountSpecifications(queryParams);
            var totalCount = await repo.CountAsync(countSpecs);

            return new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, totalCount , mappedProducts);
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var specs = new ProductWithBrandAndTypeSpecifications(id);

            var product = await _unitOfWork.GetRepository<Product, int>().GetByIDAsync(specs);
            if (product is null) throw new ProductNotFoundException(id);
            return _mapper.Map<ProductDto>(product);
        }
    }
}
