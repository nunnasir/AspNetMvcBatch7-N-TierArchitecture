namespace StudentManagement.Model;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Order> Orders { get; set; }
}


//   Customer (Nasir)
//   Order (1, Customer-10)
//   Order (2, Customer-10)