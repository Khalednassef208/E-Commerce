using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ProductModule
{
	public class ProductQueryParameters
	{


		private const int DefaultPageIndex = 5;
		private const int MaxDefaultIndex  = 10;
		public int? typeId {  get; set; }
		public int? brandId { get; set; }
		public SortingOptions? sortingOptions { get; set; }

	    public string? SearchValue { get; set; }

		public int PageIndex { get; set; } = 1;


		private int pagesize= DefaultPageIndex;

		public int PageSize
		{
			get { return pagesize; }
			set { pagesize = value  > MaxDefaultIndex? MaxDefaultIndex:value; }
		}


	}
}
