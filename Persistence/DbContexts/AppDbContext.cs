using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Type = Domain.Models.ProductModule.Type;

namespace Persistence.DbContexts
{
	public class AppDbContext :DbContext
	{


		public AppDbContext(DbContextOptions<AppDbContext>  options):base(options)
		{
			
		}


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			//base.OnModelCreating(modelBuilder);

			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}


		public DbSet<Product>  Products { get; set; }
		public DbSet<Type> Types { get; set; }
		public DbSet<Brand>  Brands { get; set; }	
	}
}
