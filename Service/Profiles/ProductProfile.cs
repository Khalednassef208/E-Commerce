using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using Service;
using Service.Profiles;
using Shared.ProductModule;
using Type = Domain.Models.ProductModule.Type;

namespace Persistence.Profiles
{
	public class ProductProfile :Profile
	{
		//private readonly IConfiguration configuratoin;

		public ProductProfile()
		{
			CreateMap<Product, ProductDto>()
			  .ForMember(dit => dit.BrandName, options => options.MapFrom(sr => sr.Brand.Name))
			  .ForMember(dit => dit.TypeName, options => options.MapFrom(sr => sr.Type.Name))
			 ;//   .ForMember(dist => dist.PictureUrl, options => options.MapFrom<PictureUrlResolver>()) ;
			
			
			CreateMap<Type, TypeDto>();
			CreateMap<Brand, BrandDto>();
			//configuratoin = Configuratoin;
		}
	}
}
