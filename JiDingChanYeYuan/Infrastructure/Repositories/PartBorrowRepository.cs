using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 部品借用记录仓储实现类
    /// 实现IPartBorrowRepository接口，提供部品借用记录的CRUD操作
    /// </summary>
    public class PartBorrowRepository : IPartBorrowRepository
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">数据库上下文，用于数据库操作</param>
        private readonly MyDbContext _dbContext;
        public PartBorrowRepository(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 创建部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        public async Task Create(PartBorrow partBorrow)
        {
            await _dbContext.PartBorrows.AddAsync(partBorrow);
        }

        /// <summary>
        /// 删除部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns> 
        public async Task Delete(PartBorrow partBorrow)
        {
             _dbContext.PartBorrows.Remove(partBorrow);
        }

        /// <summary>
        /// 获取所有部品拆借记录
        /// </summary>
        /// <returns>部品拆借记录列表</returns>
        public async Task<IEnumerable<PartBorrow>> GetAll()
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).ToListAsync();
        }

        /// <summary>
        /// 获取所有未归还的部品拆借记录
        /// </summary>
        /// <returns>未归还记录列表</returns>
        public async Task<IEnumerable<PartBorrow>> GetUnreturned()
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).Where(p => !p.IsReturned).ToListAsync();
        }

        /// <summary>
        /// 获取所有已归还的部品拆借记录
        /// </summary>
        /// <returns>已归还记录列表</returns>
        public async Task<IEnumerable<PartBorrow>> GetReturned()
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).Where(p => p.IsReturned).ToListAsync();
        }

        /// <summary>
        /// 根据借用记录员工ID获取部品借用记录列表
        /// </summary>
        /// <param name="employeeId">借用记录ID</param>
        /// <returns>部品借用记录列表</returns>
        public async Task<IEnumerable<PartBorrow>> GetByEmployeeId(int employeeId)
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).Where(p => p.EmployeeId == employeeId).ToListAsync();
        }

        /// <summary>
        /// 根据借用记录机器ID获取部品借用记录列表
        /// </summary>
        /// <param name="machineId">借用记录ID</param>
        /// <returns>部品借用记录列表</returns>
        public async Task<IEnumerable<PartBorrow>> GetByMachineId(int machineId)
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).Where(p => p.MachineId == machineId).ToListAsync();
        }

        /// <summary>
        /// 根据ID获取部品借用记录
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <returns>部品借用记录实体</returns>
        public async Task<PartBorrow> GetById(int id)
        {
            return await _dbContext.PartBorrows.Include(p => p.Machine).FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// 保存所有更改到数据库
        /// </summary>
        /// <returns>异步任务，返回保存结果（成功/失败）</returns>
        public async Task<bool> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新部品借用记录信息
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        public async Task Update(PartBorrow partBorrow)
        {
            _dbContext.PartBorrows.Update(partBorrow);
        }
    }
}
