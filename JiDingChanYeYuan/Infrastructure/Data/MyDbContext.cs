using JiDingChanYeYuan.Config.ModuleConfig;
using JiDingChanYeYuan.DoMain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Runtime;

namespace JiDingChanYeYuan.Infrastructure.Data
{
    public class MyDbContext:DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Machine> Machines { get; set; }
        public DbSet<PartBorrow> PartBorrows { get; set; }
        public DbSet<PartDamage> PartDamages { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Restoration> Restorations { get; set; }

        private readonly IOptionsSnapshot<DbSettings> _configGet;

        public MyDbContext(IOptionsSnapshot<DbSettings> configGet)
        {
            _configGet = configGet;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var latestConnStr = _configGet.Value.ConnectionString;
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 29));
            optionsBuilder.UseMySql(latestConnStr,serverVersion);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
