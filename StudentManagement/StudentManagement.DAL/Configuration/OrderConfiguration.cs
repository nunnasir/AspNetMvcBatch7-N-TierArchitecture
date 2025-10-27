using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Model;

namespace StudentManagement.DAL.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasOne(s => s.Customer)
            .WithMany(s => s.Orders)
            .HasForeignKey(s => s.CustomerId)
            .IsRequired();

        builder.HasMany(s => s.OrderItems)
            .WithOne(s => s.Order)
            .HasForeignKey(s => s.Order)
            .IsRequired();
    }
}

// 
