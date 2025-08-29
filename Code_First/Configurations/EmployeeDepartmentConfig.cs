using EF_Core_A04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A04.Configurations;

internal class EmployeeDepartmentConfig : IEntityTypeConfiguration<EmployeeDepartment>
{
    public void Configure(EntityTypeBuilder<EmployeeDepartment> builder)
    {
        builder.ToView("EmployeeDepartmentView").HasNoKey();
    }
}
