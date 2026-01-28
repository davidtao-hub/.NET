using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 机器仓储接口
    /// </summary>
    public interface IMachineRepository
    {
        /// <summary>
        /// 异步添加机器
        /// </summary>
        /// <param name="machine">要添加的机器实体</param>
        /// <returns>一个任务，完成时表示添加操作已完成</returns>
        Task AddAsync(Machine machine);

        /// <summary>
        /// 异步获取所有机器
        /// </summary>
        /// <returns>一个任务，完成时包含所有机器的可枚举集合</returns>
        Task<IEnumerable<Machine>> GetAllAsync();

        /// <summary>
        /// 异步获取指定ID的机器
        /// </summary>
        /// <param name="id">要获取的机器ID</param>
        /// <returns>一个任务，完成时包含指定ID的机器实体</returns>
        Task<Machine> GetByIdAsync(int id);

        /// <summary>
        /// 异步更新机器
        /// </summary>
        /// <param name="machine">要更新的机器实体</param>
        /// <returns>一个任务，完成时表示更新操作已完成</returns>
        Task UpdateAsync(Machine machine);

        /// <summary>
        /// 异步删除机器
        /// </summary>
        /// <param name="id">要删除的机器ID</param>
        /// <returns>一个任务，完成时表示删除操作已完成</returns>
        Task DeleteAsync(int id);

        /// <summary>
        /// 异步保存所有更改
        /// </summary>
        /// <returns>一个任务，完成时表示所有更改已保存</returns>
        Task<bool> SaveChangesAsync();
    }
}
