using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Concrats
{
	public interface IGenericRepository<TEntity, TKey> where TEntity : BaseModel<TKey>
	{



		public Task<IEnumerable<TEntity>> GetAllAsync();


		public Task<TEntity?> GetByIdAsync(TKey id);


		public Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey>  specification);


		public Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> Specification);

		

		public void Add(TEntity entity);

		public void Delete(TEntity entity);
		public void Update(TEntity entity);



		




	}
}
