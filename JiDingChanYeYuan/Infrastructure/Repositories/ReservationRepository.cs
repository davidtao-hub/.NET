using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
        /// <summary>
        /// 预约记录仓储实现类
        /// </summary>
        public class ReservationRepository : IReservationRepository
        {
        private readonly MyDbContext _context;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public ReservationRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Reservation reservation)
        {
            await _context.Reservations.AddAsync(reservation);
        }

        public async Task DeleteAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            _context.Reservations.Remove(reservation);
        }

        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            return await _context.Reservations
                .Include(r => r.Machine)
                .ToListAsync();
        }

        public async Task<Reservation> GetByIdAsync(int id)
        {
          return await _context.Reservations.FindAsync(id);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task UpdateAsync(Reservation reservation)
        {
            var tmp = await _context.Machines.FindAsync(reservation.MachineId);
            _context.Reservations.Update(reservation);
        }
    }
}
