using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Concrats;
using Service_Abstraction;

namespace Service
{
	public class ServiceManager(IUnitOfWork _unitWork, IMapper _mapper, IBasketRepository _basketRepository) : IServiceManager
	{




		private readonly IUnitOfWork unitWork = _unitWork;
		private readonly IMapper mapper = _mapper;
		private readonly IBasketRepository basketRepository= _basketRepository;

		private readonly Lazy<IProductService> _lazyProductService =
					   new Lazy<IProductService>(() => new ProductService(_unitWork, _mapper));

		private readonly Lazy<IBasketService> _lazyBasketService =
					  new Lazy<IBasketService>(() => new BasketService(_basketRepository, _mapper));

		private readonly Lazy<IOrderService> _lazyOrderService =
								new Lazy<IOrderService>(() => new OrderService(_mapper, _basketRepository, _unitWork));
		public IProductService ProductService => _lazyProductService.Value;

		public IBasketService BasketService =>  _lazyBasketService.Value;

		public IOrderService OrderService => _lazyOrderService.Value;
	}
}
