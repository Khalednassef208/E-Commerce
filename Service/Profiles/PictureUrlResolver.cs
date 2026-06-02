using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using Shared.ProductModule;

namespace Service.Profiles
{
	public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
	{
		private readonly IConfiguration _configuration;

		public PictureUrlResolver(IConfiguration Configuration)
		{
			_configuration = Configuration;
		}
		public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
		{
			if (string.IsNullOrEmpty(source.PictureUrl))
				return string.Empty;

			else
			{
				var Url = $"{_configuration.GetSection("Url")["baseUrl"]}{source.PictureUrl}";
				return Url;
					 
		
			}
		}
	}
}
