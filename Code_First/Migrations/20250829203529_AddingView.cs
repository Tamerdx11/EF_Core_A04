using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_A04.Migrations;

/// <inheritdoc />
public partial class AddingView : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"Create View EmployeeDepartmentView
as
Select e.Id as EmployeeId, d.Id as DepartmentId, e.Name as EmployeeName, d.Name as DepartmentName
From Employees e join Departments d
on e.DepartmentId = d.Id ");

    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"Drop View EmployeeDepartmentView");

    }
}
