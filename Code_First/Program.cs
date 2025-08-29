using EF_Core_A04.Context;
using EF_Core_A04.Models;
using System.Threading.Tasks;

namespace EF_Core_A04;

internal class Program
{
    static async Task Main()
    {
        //using var context = new CompanyContext();

        #region Join & GroupJoin
        //var result1 = from e in context.Employees
        //             join d in context.Departments
        //             on e.DepartmentId equals d.Id
        //             select new
        //             {
        //                 EmployeeName = e.Name,
        //                 DepartmentName = d.Name
        //             };
        //foreach (var item in result1)
        //    Console.WriteLine(item);


        //var result2 = context.Employees.Join(context.Departments,
        //    e => e.DepartmentId,
        //    d => d.Id,
        //    (e, d) => new
        //    {
        //        EmployeeName = e.Name,
        //        DepartmentName = d.Name
        //    });

        //foreach (var item in result2)
        //    Console.WriteLine(item);

        //var result3 = context.Departments.GroupJoin(context.Employees,
        //    d => d.Id,
        //    e => e.DepartmentId,
        //    (d, e) => new
        //    {
        //        DepartmentName = d.Name,
        //        Employees = e
        //    });

        //foreach (var item in result3)
        //{
        //    Console.WriteLine($"Department:{item.DepartmentName} , Count: {item.Employees.Count()}");
        //    foreach (var e in item.Employees)
        //        Console.WriteLine($"Name: {e.Name}, Email:{e.Email}");
        //    Console.WriteLine();
        //}

        #endregion

        #region View
        //var data = context.EmployeeDepartmentView.ToList();

        //foreach(var item in data)
        //    Console.WriteLine($"Emp_Id: {item.EmployeeId}, Emp_Name: {item.EmployeeName}, Dept_Id: {item.DepartmentId}, Dept_Name: {item.DepartmentName}");

        #endregion

        #region Database First

        using var context = new NorthwindContext();

        //var emplpyees = context.Employees;

        //foreach(var e in emplpyees)
        //    Console.WriteLine($"Name: {e.FirstName}, Email: {e.Country}");

        //var result = await context.Procedures.SelectALLEmployeesAsync();

        //foreach (var e in result)
        //    Console.WriteLine($"Name: {e.FirstName}, Email: {e.Country}");

        #endregion


        Console.ReadKey();
    }
}
