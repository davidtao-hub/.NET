using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 复原记录仓储实现类
    /// </summary>
    public class RestorationRepository : IRestorationRepository
    {
        private readonly MyDbContext _dbContext;

        /// <summary>
        /// 构造函数，初始化数据库上下文
        /// </summary>
        /// <param name="dbContext">数据库上下文实例</param>
        public RestorationRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 添加复原记录
        /// </summary>
        /// <param name="restoration">要添加的复原记录实体</param>  
        public async Task Add(Restoration restoration)
        {
            await _dbContext.Restorations.AddAsync(restoration);
        }

        /// <summary>
        /// 删除复原记录
        /// </summary>
        /// <param name="id">要删除的复原记录的主键ID</param>  
        public async Task Delete(Restoration restoration)
        {
            _dbContext.Restorations.Remove(restoration);
        }

        /// <summary>
        /// 检查复原记录是否存在
        /// </summary>
        /// <param name="id">要检查的复原记录的主键ID</param>
        /// <returns>如果存在则返回true，否则返回false</returns>
        public Task<bool> Exists(int id)
        {
            return Task.FromResult(_dbContext.Restorations.Any(r => r.Id == id));
        }

        /// <summary>
        /// 获取所有复原记录
        /// </summary>
        /// <returns>所有复原记录的集合</returns>
        public Task<IEnumerable<Restoration>> GetAll()
        {
            return Task.FromResult(_dbContext.Restorations.AsEnumerable());
        }

        /// <summary>
        /// 根据主键ID获取复原记录
        /// </summary>
        /// <param name="id">要获取的复原记录的主键ID</param>
        /// <returns>指定主键ID的复原记录实体</returns>
        public async Task<Restoration> GetById(int id)
        {
            return await _dbContext.Restorations.Include(r => r.Machines).FirstOrDefaultAsync(r => r.Id == id);
        }

        /// <summary>
        /// 获取所有关联的机器
        /// </summary>
        /// <param name="id">复原记录的主键ID</param>
        /// <returns>所有关联的机器的集合</returns>
        public async Task<IEnumerable<Machine>> GetMachines(int id)
        {
            return await _dbContext.Machines.Where(m => m.Id == id).ToListAsync();
        }

        public async Task<List<DateTime>> GetRestorationDatesByMonthAsync(int year, int month)
        {
            return await _dbContext.Restorations
                .Where(r => r.RestorationDate.Year == year && r.RestorationDate.Month == month)
                .Select(r => r.RestorationDate.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();
        }

        public async Task<List<Restoration>> GetByDateAsync(DateTime date)
        {
            var day = date.Date;
            return await _dbContext.Restorations
                .Include(r => r.Machines)
                .Where(r => r.RestorationDate.Date == day)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>如果保存成功则返回true，否则返回false</returns>
        public async Task<bool> SaveChanges()
        {
            return await _dbContext.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新复原记录
        /// </summary>
        /// <param name="restoration">要更新的复原记录实体</param>
        public async Task Update(Restoration restoration)
        {
             _dbContext.Restorations.Update(restoration);
        }
    }
}
