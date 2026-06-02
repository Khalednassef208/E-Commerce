using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Concrats;
using Domain.Models.ProductModule;

namespace Service.Specifications
{
	public  abstract class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey>
						   where TEntity : BaseModel<TKey>
	{


		protected BaseSpecification(Expression<Func<TEntity, bool>>  creritiaPama)
		{
			Creritia = creritiaPama;
		}

		public Expression<Func<TEntity, bool>> Creritia { get; private set; }

		public List<Expression<Func<TEntity, object>>> ListInclude { get; } = [];



		protected void ApplyInclude(Expression<Func<TEntity, object>> IncludeParam)
		{
			ListInclude.Add(IncludeParam);
		}



		// Order by

		public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }


		protected void ApplyOrderBy(Expression<Func<TEntity, object>> OrderByDescParam)
		{
			OrderByDescending = OrderByDescParam;
		}
		public Expression<Func<TEntity, object>> OrderBy { get; private set; }

		protected void ApplyOrderByDesc(Expression<Func<TEntity, object>>   OderByParam)
		{
			OrderBy = OderByParam;
		}




		public int Take { get; private set; }

		public int Skip { get; private set; }

		public bool IsPaginated { get; set; }

		protected void ApplPagintion(int PageSize, int PageIndex)
		{
			IsPaginated= true;	
			Take= PageSize;
			 Skip= (PageIndex -1)* PageSize;
		}



	}








}
