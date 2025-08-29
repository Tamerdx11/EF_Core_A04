namespace EF_Core_A04.Models;

internal class EmployeeDepartment
{
    public int EmployeeId { get; set; }
    public int DepartmentId { get; set; }
    public string EmployeeName { get; set; } = default!;
    public string DepartmentName { get; set; } = default!;
}
