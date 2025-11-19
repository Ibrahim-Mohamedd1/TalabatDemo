using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceAbstractionLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer
{
    public class ServiceManger(IUnitOfWork _unitOfWork , 
                               IMapper _mapper ,  
                               IBasketRepository _basketRepository ,
                               UserManager<ApplicationUser> userManager,
                               IConfiguration _configuration) : IServiceManger
    {
        private readonly Lazy<IProductService> _lazyProductService
                    =new Lazy<IProductService>(() => new ProductService(_unitOfWork , _mapper));
        public IProductService ProductService => _lazyProductService.Value;

        private readonly Lazy<IBasketService> _lazyBasketService
                    =new Lazy<IBasketService>(() => new BasketService( _basketRepository  , _mapper));
        public IBasketService BasketService => _lazyBasketService.Value;

        private readonly Lazy<IAuthenticationService> _lazyAuthenticationService
                    = new Lazy<IAuthenticationService>(() => new AuthenticationService(userManager , _configuration , _mapper));
        public IAuthenticationService AuthenticationService => _lazyAuthenticationService.Value;

        private readonly Lazy<IOrderService> _lazyOrderService
                    = new Lazy<IOrderService>(() => new OrderService(_mapper, _basketRepository, _unitOfWork));
        public IOrderService OrderService => _lazyOrderService.Value;
    }
}
