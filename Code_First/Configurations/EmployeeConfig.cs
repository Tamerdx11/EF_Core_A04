using EF_Core_A04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A04.Configurations;

internal class EmployeeConfig : IEntityTypeConfiguration<Employee2>
{
    public void Configure(EntityTypeBuilder<Employee2> builder)
    {
        builder.ToTable("Employees").HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(100);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId);
    }
}
