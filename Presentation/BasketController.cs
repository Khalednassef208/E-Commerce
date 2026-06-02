using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;
using Shared.BasketModuleDto;

namespace Presentation
{
	[ApiController]
	[Route("api/[Controller]")]

	public class BasketController :ControllerBase
	{
		private readonly IServiceManager _manager;

		public BasketController(IServiceManager manager)
		{
			this._manager = manager;
		}


		[HttpGet]
		public async Task <ActionResult<BasketDto>>  GetBasketAsync(string key)
		{
			 var basket=  await _manager.BasketService.GetBasketAsync(key);
			return Ok(basket);
		}


		[HttpPost]
		public async Task <ActionResult<BasketDto>> CreatedOrupdate(BasketDto basket)
		{
			var basketToReturn= await  _manager.BasketService.GetOrUpdateBasketAsync(basket);
			return Ok(basketToReturn);
		}


		[HttpDelete]
		public async Task<ActionResult<bool>>    DeleteBasketAsync(string key)
		{
			 var IsDeleted= await  _manager.BasketService.DeleteBasketAsync(key);
			return Ok(IsDeleted);
		}
	}
}
