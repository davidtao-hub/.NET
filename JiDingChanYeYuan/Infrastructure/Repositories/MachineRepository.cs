using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 机器仓储实现类
    /// </summary>
    public class MachineRepository : IMachineRepository
    {
         private readonly MyDbContext _context;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public MachineRepository(MyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 添加新机器
        /// </summary>
        /// <param name="machine">要添加的机器实体</param>
        /// <returns>异步任务</returns>
        public async Task AddAsync(Machine machine)
        {
            await _context.Machines.AddAsync(machine);
        }

        /// <summary>
        /// 删除指定ID的机器
        /// </summary>
        /// <param name="id">要删除的机器ID</param>
        /// <returns>异步任务</returns>
        public async Task DeleteAsync(int id)
        {
            var machine = await _context.Machines.FindAsync(id);
            _context.Machines.Remove(machine);
        }

        /// <summary>
        /// 获取所有机器
        /// </summary>
        /// <returns>包含所有机器的异步任务</returns>   
        public async Task<IEnumerable<Machine>> GetAllAsync()
        {
            return await _context.Machines.ToListAsync();
        }
        
        /// <summary>
        /// 根据ID获取指定机器
        /// </summary>
        /// <param name="id">要获取的机器ID</param>
        /// <returns>包含指定机器的异步任务</returns>
        public async Task<Machine> GetByIdAsync(int id)
        {
            return await _context.Machines.FindAsync(id);
        }

        /// <summary>
        /// 更新指定机器
        /// </summary>
        /// <param name="machine">要更新的机器实体</param>
        /// <returns>异步任务</returns>
        public async Task UpdateAsync(Machine machine)
        {
            _context.Machines.Update(machine);
        }


        /// <summary>
        /// 异步保存所有更改
        /// </summary>
        /// <returns>一个任务，完成时表示所有更改已保存</returns>
        public async Task<bool> SaveChangesAsync()
        {
            int  result =  await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}
