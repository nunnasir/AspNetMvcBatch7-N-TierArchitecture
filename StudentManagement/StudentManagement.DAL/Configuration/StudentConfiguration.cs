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

        builder.HasOne(s => s.Address)
            .WithOne(s => s.Student)
            .HasForeignKey<StudentsAddress>(s => s.StudentId)
            .IsRequired();

        //builder.HasOne(s => s.Address)
        //    .WithOne(s => s.Student)
        //    .HasForeignKey<StudentsAddress>("StudentExplicitId")
        //    .IsRequired();
    }
}
