using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;
using Shared.OrderDtoModule;

namespace Presentation
{

	[ApiController]
	[Route("api/[Controller]")]
	public class OrderController :ControllerBase
	{
		private readonly IServiceManager _serviceManager;

		public OrderController(IServiceManager ServiceManager)
		{
			_serviceManager = ServiceManager;
		}



		[HttpPost]

		public async Task<ActionResult> CreateOrder(OrderDto orderDto)
		{
			var email = "khalednassef297@gmail.com";
		    var order=	 await _serviceManager.OrderService.CreateOrder(orderDto, email);
			 return Ok(order);	
		}



		[HttpGet("delivery")]
		public    async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetAllDeliveryMethod()
		{
		   var delivery=  await	_serviceManager.OrderService.GetDeliveryMethodsAsync();
		      return Ok(delivery);
		}


		[HttpGet("orders")]
		public async Task<ActionResult<IEnumerable<OrderDto>>> GetAllOrders()
		{
			string email = "khalednassef297@gmail";
		  var orders= await	_serviceManager.OrderService.GetAllOrdersAsync(email);

			  return Ok(orders);
		}



		[HttpGet("{key}")]
		public async Task<ActionResult<OrderToReturn>> GetOrderById(Guid key)
		{
			  var order = await    _serviceManager.OrderService.GetOrderByIdAsync(key);
		      return Ok(order);
		}   




	}
}
