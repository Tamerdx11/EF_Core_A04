using EF_Core_A04.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_A04.Context;

internal class CompanyContext : DbContext
{
    public DbSet<Employee2> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<EmployeeDepartment> EmployeeDepartmentView { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("server = .; database = Company2; trusted_connection = true; TrustServerCertificate = true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyContext).Assembly);
    }
}
