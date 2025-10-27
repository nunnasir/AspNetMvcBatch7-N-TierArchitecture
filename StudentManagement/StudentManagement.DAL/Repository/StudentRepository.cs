using Microsoft.EntityFrameworkCore;
using StudentManagement.Model;

namespace StudentManagement.DAL.Repository;

public class StudentRepository
{
    private readonly StudentManagementDbContext _context;
    public StudentRepository(StudentManagementDbContext context)
    {
        _context = context;
    }

    /*
     *  
     *  SELECT S.StudentId, S.Name, C.Id, C.Name 
        FROM StudentCourse SC
        JOIN Students S On S.StudentId = SC.StudentsStudentId
        JOIN Courses C ON C.Id = SC.CoursesId
     */

    public IEnumerable<Student> GetAll()
    {
        using var transaction = _context.Database.BeginTransaction();

        try
        {
            _context.Students.Add(new Student { Name = "Nasir Uddin"});
            _context.SaveChanges();

            _context.Courses.Add(new Course { Code = "Test02", Name = "Test Curse 2" });
            _context.SaveChanges();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
        }






        var student = _context.Students.FirstOrDefault(x => x.StudentId == 1);
        student.Name = "Abdur Rahim";
        _context.SaveChanges();


        //string student = "rahim";

        //var result = _context.Students.FromSqlRaw($"SELECT * FROM Students WHERE Name = '{student}'");
        //var result = _context.Students.FromSqlInterpolated($"SELECT * FROM Students WHERE Name = {student}");
        //var resultQuery = result.ToQueryString();
        //var studentData = result.ToList();

        var query2 = _context.Students
            .Include(s => s.Address)
            .Select(x => new
            {
                x.StudentId,
                x.Name,
                x.Address.City
            });

        var queryString2 = query2.ToQueryString();
        var queryResult = query2.ToList();

        int pageSize = 5;
        int PageNumber = 2;

        var query = _context.Students.AsNoTracking()
            .OrderByDescending(x => x.Name)
            .Skip((PageNumber - 1) * pageSize)
            .Take(5);
        
        var queryString = query.ToQueryString();

        return query.ToList();
    }

    // Page Sise: 5
    // Page Number: 1
    // SKip: ((PageNumber - 1) * 5)



    // Server:
    // 
    // Database:   


    // Order: 5
    // Payment: 5



    public void Add(Student student)
    {
        using var transaction = _context.Database.BeginTransaction();

        try
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            _context.Courses.Add(new Course { Code = "Test01", Name = "Test Curse" });
            _context.SaveChanges();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
        }
    }
}
