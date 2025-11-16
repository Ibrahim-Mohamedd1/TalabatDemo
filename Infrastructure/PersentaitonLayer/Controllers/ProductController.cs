using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared;
using Shared.DTOS.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersentaitonLayer.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController (IServiceManger _serviceManger): ControllerBase
    {
        //Get All Products
        [HttpGet]  //Get :: BaseUrl/api/Products
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQueryParams queryParams) 
        {
            var products = await _serviceManger.ProductService.GetAllProductAsync(queryParams);
            return Ok(products);
        }


        //Get Product By ID
        [HttpGet("{id:int}")]   //Get :: BaseUrl/api/Products?
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _serviceManger.ProductService.GetProductByIdAsync(id);
            return Ok(product);
        }


        //Get All Brands
        [HttpGet("brands")] //Get :: BaseUrl/api/Products/Brands
        public async Task<ActionResult<BrandDto>> GetAllBrands()
        {
            var brands = await _serviceManger.ProductService.GetAllBrandsAsync();
            return Ok(brands);
        }


        //Get All Types
        [HttpGet("types")] //Get :: BaseUrl/api/Products/Types
        public async Task<ActionResult<TypeDto>> GetAllTypesAsync()
        {
            var types = await _serviceManger.ProductService.GetAllTypesAsync();
            return Ok(types);
        }


    }
}
