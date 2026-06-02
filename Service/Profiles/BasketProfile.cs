using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models.BasketModule;
using Shared.BasketModuleDto;

namespace Service.Profiles
{
	public class BasketProfile :Profile
	{

		public BasketProfile()
		{

			CreateMap<BasketItem, BasketItemDto>().ReverseMap();

			CreateMap<CustomerBasket, BasketDto>().ReverseMap();
			
		}
	}
}
