using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Concrats
{
	public interface IUnitOfWork
	{


		public Task<int> SaveChangeAsync();




		// Generate Repository
		public IGenericRepository<TEntity, TKey>  GetRepository<TEntity, TKey>()
			                          where TEntity:BaseModel<TKey>;
	}
}
