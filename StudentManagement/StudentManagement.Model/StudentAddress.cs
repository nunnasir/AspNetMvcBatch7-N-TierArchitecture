namespace StudentManagement.Model;

public class StudentsAddress
{
    public int Id { get; set; }
    public string City { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
}
