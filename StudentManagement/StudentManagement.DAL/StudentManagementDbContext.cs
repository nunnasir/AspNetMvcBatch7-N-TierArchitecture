using Microsoft.EntityFrameworkCore;
using StudentManagement.Model;

namespace StudentManagement.DAL;

public class StudentManagementDbContext : DbContext
{
    public StudentManagementDbContext(DbContextOptions<StudentManagementDbContext> options) : base(options) {}

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudentsAddress> StudentAddresses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new Configuration.StudentConfiguration());
        modelBuilder.ApplyConfiguration(new Configuration.CourseConfiguration());
    }
}
