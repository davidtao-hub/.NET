using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 员工仓储接口
    /// </summary>
    public interface IEmployeeRepository
    {
        
        /// <summary>
        /// 根据ID获取员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>员工实体</returns>
        Task<Employee> GetById(int id);
        /// <summary>
        /// 添加员工
        /// </summary>
        /// <param name="employee">员工实体</param>
        /// <returns>异步任务</returns>
        Task Add(Employee employee);
        /// <summary>
        /// 更新员工
        /// </summary>
        /// <param name="employee">员工实体</param>
        /// <returns>异步任务</returns>
        Task Update(Employee employee);
        /// <summary>
        /// 删除员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>异步任务</returns>
        Task Delete(int id);
        /// <summary>
        /// 获取所有员工
        /// </summary>
        /// <returns>员工实体列表</returns>
        Task<IEnumerable<Employee>> GetAll();
        /// <summary>
        /// 检查员工是否存在
        /// </summary>
        /// <param name="id">要检查的员工的主键ID</param>
        /// <returns>如果存在则返回true，否则返回false</returns>
        Task<bool> Exists(int id);

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>异步任务</returns>
        Task<bool> SaveChanges();
        
        /// <summary>
        /// 根据ID获取员工权限
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>员工实体</returns>
        Task<Employee> GetPermissionById(int id);
    }
}
