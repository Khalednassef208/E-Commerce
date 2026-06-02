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
	public class OrderConfiguration : IEntityTypeConfiguration<Order>
	{
		public void Configure(EntityTypeBuilder<Order> builder)
		{
			builder.ToTable("Orders");

			builder.HasMany(o => o.Items)
				.WithOne();


			builder.HasOne(o => o.DeliveryMethod)
				.WithMany()
				.HasForeignKey(o => o.DeliveryMethodId);


			builder.OwnsOne(a => a.Address);
		}
	}
}
