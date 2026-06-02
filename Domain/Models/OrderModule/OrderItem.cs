using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Models.OrderModule
{
	public class OrderItem:BaseModel<int> 
	{
		public ProductItemOrder Product { get; set; } = default!;

		public decimal Price { get; set; }
		public int Quantity { get; set; }




	}
}
