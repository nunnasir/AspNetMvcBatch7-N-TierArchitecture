using Microsoft.EntityFrameworkCore;
using StudentManagement.Model;

namespace StudentManagement.DAL;

public class StudentManagementDbContext : DbContext
{
    public StudentManagementDbContext(DbContextOptions<StudentManagementDbContext> options) : base(options) {}

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudentsAddress> StudentAddresses { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new Configuration.StudentConfiguration());
        modelBuilder.ApplyConfiguration(new Configuration.CourseConfiguration());

        modelBuilder.Entity<StudentsAddress>()
            .HasOne(sa => sa.Student)
            .WithOne(s => s.Address)
            .HasForeignKey<StudentsAddress>(s => s.StudentId)
            .IsRequired();

        modelBuilder.Entity<Student>()
            .HasMany(s => s.Courses)
            .WithMany(c => c.Students)
            .UsingEntity(c => c.ToTable("StudentCourse"));
    }
}
