using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;
using Shared.ProductModule;

namespace Presentation
{




	[ApiController]
	[Route("api/[Controller]")]
	public class ProductController  :ControllerBase
	{
		private readonly IServiceManager _serviceManager;

		public ProductController(IServiceManager ServiceManager)
		{
			_serviceManager = ServiceManager;
		}



		[HttpGet("products")]
		[Cashe]
		public async Task<ActionResult<ProductDto>> GetAllProducts([FromQuery]ProductQueryParameters QueryParam)
		{
		   var products= await	_serviceManager.ProductService.GetAllProductsAsync(QueryParam);
			return Ok(products);
		}



		[HttpGet("{id}")]
		public async Task<ActionResult<ProductDto>> GetProductById( int id)
		{
		  var product = await	_serviceManager.ProductService.GetProductByIdAsync(id);
			return Ok(product);	
		}



		[HttpGet("types")]
		public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
		{
		    var types= await	_serviceManager.ProductService.GetAllTypesAsync();	
			return Ok(types);
		}


		[HttpGet("brands")]
		public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
		{
		  var brands= await	_serviceManager.ProductService.GetAllBrandsAsync();
			return Ok(brands);
		}
	}
}
