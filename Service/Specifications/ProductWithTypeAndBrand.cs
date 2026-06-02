using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;
using Shared.ProductModule;

namespace Service.Specifications
{
	internal class ProductWithTypeAndBrand : BaseSpecification<Product, int>
	{


		public ProductWithTypeAndBrand(ProductQueryParameters QueryParam):
			base( p =>(!QueryParam.brandId.HasValue ||p.BrandId==QueryParam.brandId )&& 
			          (!QueryParam.typeId.HasValue   || p.TypeId==QueryParam.typeId) 
                       && (string.IsNullOrEmpty(QueryParam.SearchValue)  || p.Name.ToLower().Contains(QueryParam.SearchValue.ToLower())))
		{
			ApplyInclude(p => p.Brand);
			ApplyInclude(p => p.Type);
			switch (QueryParam.sortingOptions)
			{
				case SortingOptions.NameAsc:
					ApplyOrderBy(p => p.Name);
					break;

					case SortingOptions.NameDesc:
					ApplyOrderByDesc(p => p.Name);
					break;

					case SortingOptions.PriceAsc:
					ApplyOrderBy(p => p.Price);
					break;

					case SortingOptions.PriceDesc:
					ApplyOrderByDesc(p => p.Price);
					break;

				default:
					break;
			}



			ApplPagintion(QueryParam.PageSize, QueryParam.PageIndex);
		}

		public ProductWithTypeAndBrand(int id):base(p => p.Id==id)
		{
			ApplyInclude(p => p.Brand);
			ApplyInclude(p => p.Type);
		}

	}
}
