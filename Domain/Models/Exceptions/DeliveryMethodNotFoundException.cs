using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Exceptions
{
	public  sealed class DeliveryMethodNotFoundException :NotFoundException
	{


		public DeliveryMethodNotFoundException(int id ):base($"delivery method with id {id} was not found!!")
		{
			
		}
	}
}
