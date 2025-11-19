using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared.DTOS.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersentaitonLayer.Controllers
{
    [Authorize]

    public class OrderController(IServiceManger _serviceManger) : ApiBaseController
    {
        [HttpPost] //Post BaseUrl/api/Order
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            var orderToReturn = await _serviceManger.OrderService.CreateOrderAsync(orderDto, GetEmailFromToken());
            return Ok(orderToReturn);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetAllOrders()
        {
            var orders = await _serviceManger.OrderService.GetAllOrdersAsync(GetEmailFromToken());
            return Ok(orders);
        }


        [HttpGet("{id:guid}")]
        public async Task<ActionResult<IEnumerable<OrderToReturnDto>>> GetOrderById(Guid id)
        {
            var order = await _serviceManger.OrderService.GetOrderByIdAsync(id);
            return Ok(order);
        }

        //Get All DeliveryMethods
        [HttpGet("DeliveryMethod")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethods()
        {
            var deliveryMethods = await _serviceManger.OrderService.GetDeliveryMethodsAsync();
            return Ok(deliveryMethods);
        }
    }
}
