using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models.OrderModule;
using Shared.OrderDtoModule;

namespace Service.Profiles
{
	public class OrderProfile : Profile
	{


		public OrderProfile()
		{
			CreateMap<AddressDto, OrderAddress>().ReverseMap();

			CreateMap<Order, OrderToReturn>()
				  .ForMember(o => o.DeliveryMethod, o => o.MapFrom(a => a.DeliveryMethod.ShortName));


			CreateMap<OrderItem, OrderItemDto>()
				.ForMember(p => p.ProductName, p => p.MapFrom(a => a.Product.ProductName))
				 .ForMember(p => p.PictureUrl, p => p.MapFrom(a => a.Product.PictureUrl));



			CreateMap<DeliveryMethod, DeliveryMethodDto>();


		}



	}
}
