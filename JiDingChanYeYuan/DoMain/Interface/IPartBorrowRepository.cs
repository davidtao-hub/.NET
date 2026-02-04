using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 部品借用记录仓储接口
    /// </summary>
    public interface IPartBorrowRepository
    {
        /// <summary>
        /// 创建部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        Task Create(PartBorrow partBorrow);

        /// <summary>
        /// 更新部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        Task Update(PartBorrow partBorrow);

        /// <summary>
        /// 根据ID获取部品借用记录
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <returns>异步任务，返回部品借用实体</returns>
        Task<PartBorrow> GetById(int id);

        /// <summary>
        /// 根据借用记录员工ID获取部品借用记录列表
        /// </summary>
        /// <param name="employeeId">借用记录ID</param>
        /// <returns>部品借用记录列表</returns>
        Task<IEnumerable<PartBorrow>> GetByEmployeeId(int borrowId);

        /// <summary>
        /// 根据借用记录机器ID获取部品借用记录列表
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>部品借用记录列表</returns>
        Task<IEnumerable<PartBorrow>> GetByMachineId(int machineId);

        /// <summary>
        /// 获取所有部品拆借记录
        /// </summary>
        /// <returns>部品拆借记录列表</returns>
        Task<IEnumerable<PartBorrow>> GetAll();

        /// <summary>
        /// 获取所有未归还的部品拆借记录
        /// </summary>
        /// <returns>未归还记录列表</returns>
        Task<IEnumerable<PartBorrow>> GetUnreturned();

        /// <summary>
        /// 获取所有已归还的部品拆借记录
        /// </summary>
        /// <returns>已归还记录列表</returns>
        Task<IEnumerable<PartBorrow>> GetReturned();

        /// <summary>
        /// 删除部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        Task Delete(PartBorrow partBorrow);

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>异步任务，返回保存结果（成功/失败）</returns>
        Task<bool> SaveChangesAsync();

    }
}
