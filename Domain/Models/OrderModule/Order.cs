using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Models.OrderModule
{
	public class Order :BaseModel<Guid>
	{
		public Order(string userEmail, OrderAddress address, ICollection<OrderItem> items, decimal subTotal, DeliveryMethod deliveryMethod)
		{
			UserEmail = userEmail;
			Address = address;
			Items = items;
			SubTotal = subTotal;
			DeliveryMethod = deliveryMethod;
		}


		public Order()
		{
			
		}
		public string UserEmail { get; set; } = default!;
		public OrderAddress Address { get; set; } = default!;
		public ICollection<OrderItem> Items { get; set; } = [];
		public decimal SubTotal { get; set; }

		public DeliveryMethod DeliveryMethod { get; set; }= default!;

		public int  DeliveryMethodId { get; set; }

		public OrderStatus Status { get; set; } = default!;



		//public decimal Total { get => SubTotal + DeliveryMethod.Price; }
		public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;


		public decimal GetTotal()
		{
			return SubTotal + DeliveryMethod.Price;
		}


	}
}
