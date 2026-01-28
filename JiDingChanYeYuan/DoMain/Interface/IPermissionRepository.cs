using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 权限管理仓储接口
    /// </summary>
    public interface IPermissionRepository
    {
        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permission">要添加的权限实体</param>
        Task Add(Permission permission);

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="id">要删除的权限的主键ID</param>
        Task Delete(Permission permission);

        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="permission">要更新的权限实体</param>
        Task Update(Permission permission);

        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>所有权限的集合</returns>
        Task<IEnumerable<Permission>> GetAll();

        /// <summary>
        /// 根据主键ID获取权限
        /// </summary>
        /// <param name="id">要获取的权限的主键ID</param>
        /// <returns>指定主键ID的权限实体</returns>
        Task<Permission> GetById(int id);

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>如果保存成功则返回true，否则返回false</returns>
        Task<bool> SaveChanges();
    }
}
