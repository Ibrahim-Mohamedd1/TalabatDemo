using AutoMapper;
using DomainLayer.Contracts;
using ServiceAbstractionLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer
{
    public class ServiceManger(IUnitOfWork _unitOfWork , IMapper _mapper) : IServiceManger
    {
        private readonly Lazy<IProductService> _lazyProductService
                    =new Lazy<IProductService>(() => new ProductService(_unitOfWork , _mapper));
        public IProductService ProductService => _lazyProductService.Value;
    }
}
