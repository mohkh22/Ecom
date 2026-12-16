using Ecom.Core.Entities.product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Data.Config
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(30);
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.Id).IsRequired();
            builder.Property(x => x.NewPrice).IsRequired().HasColumnType("decimal(18,2)"); 
            builder.Property(x => x.OldPrice).HasColumnType("decimal(18,2)"); 
            builder.HasData(
                new Product { Id = 1, Name = "test", Description = "test", NewPrice = 10, CategoryId = 1 }
                );
        }
    }
}
