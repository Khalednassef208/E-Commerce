using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.BasketModuleDto;

namespace Service_Abstraction
{
	public interface IBasketService
	{

		Task<BasketDto> GetBasketAsync(string key);

		Task<BasketDto> GetOrUpdateBasketAsync(BasketDto basket);

		Task<bool> DeleteBasketAsync(string key);

	}
}
