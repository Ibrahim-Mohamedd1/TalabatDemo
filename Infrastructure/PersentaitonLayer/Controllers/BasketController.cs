using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using ServiceAbstractionLayer;
using Shared.DTOS.BasketDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersentaitonLayer.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketController(IServiceManger _serviceManger) : Controller
    {
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket(string key)
        {
            var basket = await _serviceManger.BasketService.GetBasketAsync(key);
            return Ok(basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateorUpdateBasket(BasketDto basket)
        {
            var result = await _serviceManger.BasketService.CreateOrUpdateBasketAsync(basket);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(string key)
        {
            var res = await _serviceManger.BasketService.DeleteBasketAsync(key);
            return Ok(res);
        }

    }
}
