using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Concrats;
using Domain.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.VisualBasic;

namespace Presentation
{
	  static class SpecificationEvalutor 
	{
	


		public   static IQueryable<TEntity>  CreateQuery<TEntity, TKey>(IQueryable<TEntity>  EntryQuery, ISpecification<TEntity, TKey>  Specification)
			                where TEntity : BaseModel<TKey>
		{

			var Query= EntryQuery;
			if (Specification.Creritia is not null)
			{
				Query = Query.Where(Specification.Creritia);
			}
			if (Specification.ListInclude is not null  && Specification.ListInclude.Count() >0)
			{ 
				//Query = Query.Include(Specification.ListInclude);
				foreach(var item in Specification.ListInclude  )
				{
					Query = Query.Include(item);	
				}
			}


			if (Specification.OrderBy is not null)
			{
				Query = Query.OrderBy(Specification.OrderBy);
			}
			if (Specification.OrderByDescending is not null)
			{
				Query = Query.OrderByDescending(Specification.OrderByDescending);
			}

			if (Specification.IsPaginated==true)
			{
				Query  =Query.Skip(Specification.Skip).Take(Specification.Take);	
			}
			return Query;

		}
			                     
	}
}
