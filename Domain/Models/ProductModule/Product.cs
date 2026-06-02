using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.ProductModule
{
	public class Product :BaseModel<int>
	{


		public string Name { get; set; } = null!;



		public string Description { get; set; }= null!;
		public string PictureUrl { get; set; } = null!;

		public decimal Price { get; set; }




		public Brand Brand { get; set; }= null!;	
		public int BrandId { get; set; }  // FK

		public Type  Type {  get; set; }= null!;
		public int   TypeId { get; set; }



	


		
	}
}
