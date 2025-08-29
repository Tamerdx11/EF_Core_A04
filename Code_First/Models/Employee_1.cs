namespace EF_Core_A04.Models;

public class Employee2
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Address { get; set; } = default!;
    public int DepartmentId { get; set; }
    public Department Department { get; set; }
}
