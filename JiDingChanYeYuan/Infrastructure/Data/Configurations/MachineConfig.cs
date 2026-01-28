using JiDingChanYeYuan.DoMain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiDingChanYeYuan.Infrastructure.Data.Configurations
{
    public class MachineConfig : IEntityTypeConfiguration<Machine>
    {
        public void Configure(EntityTypeBuilder<Machine> builder)
        {
            builder.ToTable("T_Machine");

            // machine一对多
            builder.HasMany<Reservation>(m => m.Reservations).WithOne(r => r.Machine).HasForeignKey(r => r.MachineId);
            builder.HasMany<Restoration>(s => s.Restorations).WithMany(t => t.Machines).UsingEntity(j => j.ToTable("T_Machine_Restorations"));
            builder.HasMany<PartDamage>(m=>m.PartDamages).WithOne(r=>r.Machine).HasForeignKey(r => r.MachineId);
            builder.HasMany<PartBorrow>(m=>m.PartBorrows).WithOne(r=>r.Machine).HasForeignKey(r => r.MachineId);

        }
    }
}
