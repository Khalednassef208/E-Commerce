using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbContexts
{
	public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
	{
		public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
		{
			builder.ToTable("DeliveryMethods");
			builder.Property(p => p.Price)
				.HasColumnType("decimal(8,2)");



			builder.Property(p => p.ShortName)
				.HasColumnType("varchar(50)");

			builder.Property(p => p.Description)
				.HasColumnType("varchar(100)");


			builder.Property(p => p.DeliveryTime)
				   .HasColumnType("varchar(50)");

		}
	}
}
