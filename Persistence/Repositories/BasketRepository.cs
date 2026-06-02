using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Concrats;
using Domain.Models.BasketModule;
using StackExchange.Redis;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Persistence.Repositories
{
	public class BasketRepository(IConnectionMultiplexer connectio) : IBasketRepository
	{


		private readonly IDatabase _database = connectio.GetDatabase();

		public async Task<CustomerBasket> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeSpan = null)
		{

			  var BasketJson= JsonSerializer.Serialize(basket);
		bool IsCreatedOrUpdated= await  _database.StringSetAsync(basket.Id, BasketJson, timeSpan ?? TimeSpan.FromDays(7));
			if (IsCreatedOrUpdated == true)
			{
			   return	await GetBasketAsync(basket.Id);
			}
			else return null;

		}

		public async Task<bool> DeleteBasketAsync(string key)
		{
			   
		    return await	_database.KeyDeleteAsync(key);	
		}

		public async Task<CustomerBasket?> GetBasketAsync(string key)
		{
			  var basket=       await  _database.StringGetAsync(key);
			if (basket.IsNullOrEmpty) return null;
			else return    JsonSerializer.Deserialize<CustomerBasket>(basket!);
		}
	}
}
