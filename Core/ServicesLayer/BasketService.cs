using AutoMapper;
using DomainLayer.Contracts;
using ServiceAbstractionLayer;
using Shared.DTOS.BasketDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModel;

namespace ServicesLayer
{
    public class BasketService(IBasketRepository _basketRepository , IMapper _mapper) : IBasketService
    {
        public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basket)
        {
            var customerBasket = _mapper.Map<CustomerBasket>(basket);
            var createdorUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket , null);

            if (createdorUpdatedBasket is not null) return await GetBasketAsync(basket.Id);
            else throw new Exception("Can not Update Or Create Basket , Try Again");
        }

        public async Task<bool> DeleteBasketAsync(string key)
            => await _basketRepository.DeleteBasketAsync(key);

        public async Task<BasketDto> GetBasketAsync(string key)
        {
            var basket = await _basketRepository.GetBasketAsync(key);
            if (basket is not null) return _mapper.Map<BasketDto>(basket);
            else throw new BasketNotFoundException(key);
        }
    }
}
