using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 部品损坏记录仓储实现类
    /// </summary>
    public class PartDamageRepository : IPartDamageRepository
    {
        /// <summary>
        /// 数据库上下文
        /// </summary>
        private readonly MyDbContext _dbContext;

        public PartDamageRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 创建部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录实体</param>
        /// <returns>是否创建成功</returns>
        public async Task Create(PartDamage partDamage)
        {
            await _dbContext.PartDamages.AddAsync(partDamage);
        }

        /// <summary>
        /// 删除部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录实体</param>
        /// <returns>是否删除成功</returns>
        public async Task Delete(PartDamage partDamage)
        {
            _dbContext.PartDamages.Remove(partDamage);
        }

        /// <summary>
        /// 获取所有部品损坏记录
        /// </summary>
        /// <returns>所有部品损坏记录的集合</returns>
        public async Task<IEnumerable<PartDamage>> GetAll()
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).ToListAsync();
        }

        /// <summary>
        /// 获取未还原的部品损坏记录
        /// </summary>
        /// <returns>未还原的部品损坏记录列表</returns>
        public async Task<IEnumerable<PartDamage>> GetUnrestored()
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).Where(p => !p.IsRestored).ToListAsync();
        }

        /// <summary>
        /// 获取已还原的部品损坏记录
        /// </summary>
        /// <returns>已还原的部品损坏记录列表</returns>
        public async Task<IEnumerable<PartDamage>> GetRestored()
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).Where(p => p.IsRestored).ToListAsync();
        }

        /// <summary>
        /// 根据员工ID获取部品损坏记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>该员工所有部品损坏记录的集合</returns>
        public async Task<IEnumerable<PartDamage>> GetByEmployeeId(int employeeId)
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).Where(p => p.EmployeeId == employeeId).ToListAsync();
        }

        /// <summary>
        /// 根据ID获取部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>该ID对应的部品损坏记录实体</returns>
        public async Task<PartDamage> GetById(int id)
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// 根据机器ID获取部品损坏记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>该机器所有部品损坏记录的集合</returns>
        public async Task<IEnumerable<PartDamage>> GetByMachineId(int machineId)
        {
            return await _dbContext.PartDamages.Include(p => p.Machine).Where(p => p.MachineId == machineId).ToListAsync();
        }

        /// <summary>
        /// 保存数据库上下文的更改
        /// </summary>
        /// <returns>是否保存成功</returns>
        public async Task<bool> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录实体</param>
        /// <returns>是否更新成功</returns>
        public async Task Update(PartDamage partDamage)
        {
            _dbContext.PartDamages.Update(partDamage);
        }
    }
}
