using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Concrats;
using StackExchange.Redis;

namespace Persistence.Repositories
{
	public class CasheRepository(IConnectionMultiplexer connection) : ICasheRepository
	{
		private readonly IDatabase _database= connection.GetDatabase();
		public async Task<string?> GetCashe(string casheKey)
		{
			var casheValue = await _database.StringGetAsync(casheKey);
			   return     casheValue.IsNullOrEmpty  ? null : casheValue.ToString();
		}
		public async Task SetCashe(string CasheKey, string CasheValue, TimeSpan ExpireTime)
		{

		      await	_database.StringSetAsync(CasheKey, CasheValue, ExpireTime);
		}
	}
}
