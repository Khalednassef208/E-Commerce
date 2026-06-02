using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Concrats
{
	public interface ICasheRepository
	{


		public Task<string?> GetCashe(string casheKey);

		public Task SetCashe(string CasheKey, string CasheValue, TimeSpan ExpireTime);
	}
}
