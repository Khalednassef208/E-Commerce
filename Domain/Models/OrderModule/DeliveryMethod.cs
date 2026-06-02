using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;

namespace Domain.Models.OrderModule
{
	public class DeliveryMethod :BaseModel<int>
	{

		public string ShortName { get; set; } = default!;
		public string Description { get; set; } = default!;

		public string DeliveryTime { get; set; } = default!;
		public decimal Price { get; set; }
	}
}
