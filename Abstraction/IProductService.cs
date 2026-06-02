using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.ProductModule;

namespace Service_Abstraction
{
	public interface IProductService
	{


		public Task<IEnumerable<ProductDto>> GetAllProductsAsync(ProductQueryParameters QueryParam);

		public Task<ProductDto?>   GetProductByIdAsync(int id);

		public Task<IEnumerable<BrandDto>> GetAllBrandsAsync();


		public Task<IEnumerable<TypeDto>> GetAllTypesAsync();


	}
}
