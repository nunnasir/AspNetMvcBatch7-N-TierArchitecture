using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Model;

namespace StudentManagement.DAL.Configuration;

internal class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {

        builder.ToTable("StudentCourses");

        builder.HasKey(c => c.CourseId);

        builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(10);

        builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
    }
}
