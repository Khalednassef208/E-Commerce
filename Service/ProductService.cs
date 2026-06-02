using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Concrats;
using Domain.Models.Exceptions;
using Domain.Models.ProductModule;
using Service.Specifications;
using Service_Abstraction;
using Shared.ProductModule;
using Type = Domain.Models.ProductModule.Type;

namespace Service
{
	public class ProductService : IProductService
	{
		private readonly IUnitOfWork _unitWork;
		private readonly IMapper _mappper;

		public ProductService(IUnitOfWork unitWork, IMapper  mappper)
		{
			this._unitWork = unitWork;
			this._mappper = mappper;
		}
		public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
		{

			var repo = _unitWork.GetRepository<Brand, int>();
			var brand = await repo.GetAllAsync();
			var brandMapper = _mappper.Map<IEnumerable<Brand>, IEnumerable<BrandDto>>(brand);
			return brandMapper;
		}

		public async Task<IEnumerable<ProductDto>> GetAllProductsAsync(ProductQueryParameters QueryParam)
		{
			var speccification = new ProductWithTypeAndBrand(QueryParam);

			var repo = _unitWork.GetRepository<Product, int>();	
		
			var products = await repo.GetAllAsync(speccification);	
			var ProductsMapper = _mappper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products);
			return ProductsMapper;

		
			
		

			
		}

		public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
		{
			  
			var repo= _unitWork.GetRepository<Type, int>();	
			var type =   await repo.GetAllAsync();
			var TypeMapper = _mappper.Map<IEnumerable<Type>, IEnumerable<TypeDto>>(type);
			return TypeMapper;



		}

		public async Task<ProductDto?> GetProductByIdAsync(int id)
		{
			var specification = new ProductWithTypeAndBrand(id);

			var Repo = _unitWork.GetRepository<Product, int>();
			var Product =  await Repo.GetByIdAsync(specification);
			if (Product == null)
			{
				throw new ProductNotFoundException(id);
			}
			var ProductMappper = _mappper.Map<Product, ProductDto>(Product);
			return ProductMappper;

		}
	}
}
