using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Exceptions
{
	public class ProductNotFoundException :NotFoundException
	{

		public ProductNotFoundException(int id) :base($"prduct with id {id} was not found!!")
		{
			
		}
	}
}
