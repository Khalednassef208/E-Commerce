using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.BasketModule;

namespace Domain.Concrats
{
	public interface IBasketRepository
	{


		Task<CustomerBasket?> GetBasketAsync(string key);

		Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeSpan = null);


		Task<bool> DeleteBasketAsync(string key);
	
	
	}
}
