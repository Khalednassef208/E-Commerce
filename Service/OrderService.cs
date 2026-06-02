using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Concrats;
using Domain.Models.Exceptions;
using Domain.Models.OrderModule;
using Domain.Models.ProductModule;
using Service.Specifications;
using Service_Abstraction;
using Shared.OrderDtoModule;

namespace Service
{
	public class OrderService : IOrderService
	{
		private readonly IMapper _mapper;
		private readonly IBasketRepository _basketRepository;
		private readonly IUnitOfWork _unitWork;

		public OrderService(IMapper mapper, IBasketRepository basketRepository, IUnitOfWork unitWork)
		{
			this._mapper = mapper;
			this._basketRepository = basketRepository;
			this._unitWork = unitWork;
		}
		public async Task<OrderToReturn> CreateOrder(OrderDto orderDto, string email)
		{
			var OrderAddress = _mapper.Map<AddressDto, OrderAddress>(orderDto.Address);


			var basket = await _basketRepository.GetBasketAsync(orderDto.BasketId)
				          ?? throw new BasketNotFoundException(orderDto.BasketId);



			List<OrderItem> OrderItems = [];

			var ProductRepo = _unitWork.GetRepository<Product, int>();
			foreach(var item in basket.Items)
			{

				var product =   await ProductRepo.GetByIdAsync(item.Id)
				               ?? throw new ProductNotFoundException(item.Id);

				var OrderItem = new OrderItem()
				{
					Product = new ProductItemOrder() { ProductId = product.Id, ProductName = product.Name, PictureUrl= product.PictureUrl} , 
					Price  = product.Price, 
					Quantity= item.Quantity
					   
					
						
				};
				OrderItems.Add(OrderItem);
			}


			var DeliveryMethod =  await _unitWork.GetRepository<DeliveryMethod, int>()
				                          .GetByIdAsync(orderDto.DeliveryMethodId)
							 ?? throw new DeliveryMethodNotFoundException(orderDto.DeliveryMethodId);



			var subTotal = OrderItems.Sum(i => i.Quantity * i.Price);

			var order = new Order(email, OrderAddress, OrderItems, subTotal, DeliveryMethod);


			          _unitWork.GetRepository<Order, Guid>().Add(order);	
			  await  _unitWork.SaveChangeAsync();
			       return      _mapper.Map<Order,  OrderToReturn>(order);	


		}

		public async Task<IEnumerable<OrderToReturn>> GetAllOrdersAsync(string email)
		{

			var specification = new OrderSpecification(email);

			 var order=  await  _unitWork.GetRepository<Order, Guid>().GetAllAsync(specification);
		   return	_mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturn>>(order);
		
		}

		public async Task<IEnumerable<DeliveryMethodDto>> GetDeliveryMethodsAsync()
		{
			var delivaryMethod =  await _unitWork.GetRepository<DeliveryMethod, int>().GetAllAsync();

			return _mapper.Map <IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDto>>(delivaryMethod);
		}

		public async Task<OrderToReturn> GetOrderByIdAsync(Guid key)
		{

			var specificaction = new OrderSpecification(key);

			var order =  await _unitWork.GetRepository<Order, Guid>().GetByIdAsync(specificaction);
			return _mapper.Map<Order, OrderToReturn>(order);
			

		}
	}
}
