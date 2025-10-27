using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Model;

public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public StudentsAddress Address { get; set; }
    public List<Course> Courses { get; set; }
}
