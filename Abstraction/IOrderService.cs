using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.OrderDtoModule;

namespace Service_Abstraction
{
	public interface IOrderService
	{


		Task<OrderToReturn> CreateOrder(OrderDto orderDto, string email);



		Task<IEnumerable<DeliveryMethodDto>>    GetDeliveryMethodsAsync();

		Task<IEnumerable<OrderToReturn>> GetAllOrdersAsync(string email);

		Task<OrderToReturn> GetOrderByIdAsync(Guid key);



	}
}
