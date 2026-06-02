using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Concrats;
using Service_Abstraction;

namespace Service
{
	public class CasheService : ICasheService
	{
		private readonly ICasheRepository _casheRepository;

		public CasheService(ICasheRepository casheRepository)
		{
			this._casheRepository = casheRepository;
		}
		public async Task<string?> GetCashe(string casheKey)
		{
		        var CasheValue = await	_casheRepository.GetCashe(casheKey);
			return CasheValue;
		}

		public async Task SetCashe(string casheKey, object casheValue, TimeSpan ExpireTime)
		{
			var Cashe = JsonSerializer.Serialize(casheValue);
		    await	_casheRepository.SetCashe(casheKey, Cashe, ExpireTime); 
		}
	}
}
