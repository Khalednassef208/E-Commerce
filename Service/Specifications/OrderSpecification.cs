using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.OrderModule;

namespace Service.Specifications
{
	public class OrderSpecification : BaseSpecification<Order, Guid>
	{


		public OrderSpecification(string email) :base(p => p.UserEmail == email)
		{
			ApplyInclude(p => p.DeliveryMethod);
			ApplyInclude(p => p.Items);


		}



		public OrderSpecification(Guid key) :base(p => p.Id==key)
		{
			ApplyInclude(o => o.DeliveryMethod);
			ApplyInclude(o => o.Items);
		}

	}
}
