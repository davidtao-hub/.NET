using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 部品损坏记录仓储接口
    /// </summary>
    public interface IPartDamageRepository
    {
        /// <summary>
        /// 创建部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏实体</param>
        /// <returns>异步任务</returns>
        Task Create(PartDamage partDamage);

        /// <summary>
        /// 更新部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏实体</param>
        /// <returns>异步任务</returns>
        Task Update(PartDamage partDamage);

        /// <summary>
        /// 根据ID获取部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>异步任务，返回部品损坏实体</returns>
        Task<PartDamage> GetById(int id);

        /// <summary>
        /// 根据员工ID获取部品损坏记录列表
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>部品损坏记录列表</returns>
        Task<IEnumerable<PartDamage>> GetByEmployeeId(int employeeId);

        /// <summary>
        /// 根据机器ID获取部品损坏记录列表
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>部品损坏记录列表</returns>
        Task<IEnumerable<PartDamage>> GetByMachineId(int machineId);

        /// <summary>
        /// 获取所有部品损坏记录
        /// </summary>
        /// <returns>部品损坏记录列表</returns>
        Task<IEnumerable<PartDamage>> GetAll();

        /// <summary>
        /// 获取未还原的部品损坏记录
        /// </summary>
        /// <returns>未还原的部品损坏记录列表</returns>
        Task<IEnumerable<PartDamage>> GetUnrestored();

        /// <summary>
        /// 获取已还原的部品损坏记录
        /// </summary>
        /// <returns>已还原的部品损坏记录列表</returns>
        Task<IEnumerable<PartDamage>> GetRestored();

        /// <summary>
        /// 删除部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏实体</param>
        /// <returns>异步任务</returns>
        Task Delete(PartDamage partDamage);

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>异步任务，返回保存结果（成功/失败）</returns>
        Task<bool> SaveChangesAsync();
    }
}
