using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
	public interface ICasheService
	{

		public Task<string?> GetCashe(string casheKey);


		public Task SetCashe(string casheKey, object casheValue, TimeSpan ExpireTime);

	}
}
