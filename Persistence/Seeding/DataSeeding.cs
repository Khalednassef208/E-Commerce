using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Models.OrderModule;
using Domain.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Persistence.DbContexts;
using Service_Abstraction;
using Type = Domain.Models.ProductModule.Type;

namespace Persistence.Seeding
{
	public class DataSeeding : IDataSeeding
	{
		private readonly AppDbContext _dbContext;

		public DataSeeding(AppDbContext DbContext)
		{
			_dbContext = DbContext;
		}
		public async Task DataSeed()
		{
			//  if	(await _dbContext.Database.GetPendingMigrationsAsync())
			//{
			//   await	_dbContext.Database.MigrateAsync();
			//}
			var PendingMigration = await _dbContext.Database.GetAppliedMigrationsAsync();
			if (PendingMigration.Any())
			{
			   await	_dbContext.Database.GetAppliedMigrationsAsync();
			}



			if (!_dbContext.Types.Any())
			{

				var TypesJson = File.OpenRead("..\\Persistence\\Seeding\\types.json");
				var Typesobject =  await JsonSerializer.DeserializeAsync<List<Type>>(TypesJson);
				if (Typesobject is not null)
				{
					await _dbContext.AddRangeAsync(Typesobject);
				   await	_dbContext.SaveChangesAsync();
				}
			}






			if (!_dbContext.Brands.Any())
			{

				var BrandsJson = File.OpenRead("..\\Persistence\\Seeding\\brands.json");
				var Brandsobject = await JsonSerializer.DeserializeAsync<List<Brand>>(BrandsJson);
				if (Brandsobject is not null)
				{
					await _dbContext.AddRangeAsync(Brandsobject);
					await _dbContext.SaveChangesAsync();
				}
			}




			if (!_dbContext.Products.Any())
			{

				var ProductsJson = File.OpenRead("..\\Persistence\\Seeding\\products.json");
				var Productsobject = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsJson);
				if (Productsobject is not null)
				{
					await _dbContext.AddRangeAsync(Productsobject);
					await _dbContext.SaveChangesAsync();
				}
			}



			if (!_dbContext.Set<DeliveryMethod>().Any())
			{
			   var DeliveryJson=	File.OpenRead("..\\Persistence\\Seeding\\delivery.json");
			    var DeliveryObject=  await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryJson);
			
			  if (DeliveryObject is not null)
				{
				  await	_dbContext.AddRangeAsync(DeliveryObject);
					await _dbContext.SaveChangesAsync();

				}
			}

		}
	}
}
