namespace EF_Core_A04.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public ICollection<Employee2> Employees { get; set; } = [];
}
