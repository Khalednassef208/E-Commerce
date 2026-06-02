using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.OrderDtoModule
{
	public  class OrderToReturn
	{
		public Guid Id { get; set; }
		public string UserEmail { get; set; } = null!;
		
		public AddressDto Address { get; set; }= null!;

		public DateTimeOffset OrderDate { get; set; }
		public string DeliveryMethod { get; set; } = null!;


		public string OrderStatus { get; set; } = null!;


		public decimal Total {  get; set; }
		public decimal SubTotal { get; set; }
		public ICollection<OrderItemDto> Items { get; set; } = [];

	}
}
