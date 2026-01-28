using JiDingChanYeYuan.DoMain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiDingChanYeYuan.Infrastructure.Data.Configurations
{
    public class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("T_Employee");
            builder.HasMany<Reservation>(e => e.Reservations).WithOne(r=>r.Employee).HasForeignKey(r => r.EmployeeId);
            builder.HasMany<Restoration>(e => e.Restorations).WithOne(r=>r.Employee).HasForeignKey(r => r.EmployeeId);
            builder.HasMany<PartDamage>(e => e.PartDamages).WithOne(r=>r.Employee).HasForeignKey(r => r.EmployeeId);
            builder.HasMany<PartBorrow>(e => e.PartBorrows).WithOne(r=>r.Employee).HasForeignKey(r => r.EmployeeId);

            // 一对一
            builder.HasOne(e => e.Permissions)
                   .WithOne(p => p.Employee)
                   .HasForeignKey<Permission>(p => p.EmployeeId) // 明确外键所属实体
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
