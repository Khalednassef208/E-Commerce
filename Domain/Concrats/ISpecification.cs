using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Concrats
{
	public interface ISpecification<TEntity, TKey> where TEntity : BaseModel<TKey>
	{

		public Expression<Func<TEntity, bool>>   Creritia {  get; }


		public List<Expression<Func<TEntity, object>>>   ListInclude { get; }




		
		public Expression<Func<TEntity,object>>  OrderBy { get; }
		public Expression<Func<TEntity, object>>  OrderByDescending { get; }



		public int Take { get; }
		public int Skip { get; }
		public bool IsPaginated { get; set; }
		

	}
}
