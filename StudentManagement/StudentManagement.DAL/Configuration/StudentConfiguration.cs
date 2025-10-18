using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Model;

namespace StudentManagement.DAL.Configuration;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.StudentId);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.RollNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(s => s.RollNumber).IsUnique();

        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(s => s.Email).IsUnique();

        builder.Property(s => s.IsActive).HasDefaultValue(true);
    }
}
