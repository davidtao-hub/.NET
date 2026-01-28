using JiDingChanYeYuan.DoMain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiDingChanYeYuan.Infrastructure.Data.Configurations
{
    /// <summary>
    /// 该类对与员工类的单向导航属性
    /// </summary>
    public class ReservationConfig : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("T_Reservation");
        }
    }
}
