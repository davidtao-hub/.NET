using JiDingChanYeYuan.Application.DTOs.PermissionDTO;

namespace JiDingChanYeYuan.Application.Services.PermissionService
{
    /// <summary>
    /// 权限管理应用服务接口
    /// </summary>
    public interface IPermissionService
    {
        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permission">要添加的权限实体</param>
        Task<bool> Add(CreatePermission permission);

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="id">要删除的权限的主键ID</param>
        Task<bool> Delete(int id);

        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="permission">要更新的权限实体</param>
        Task<bool> Update(UpdatePermission permission);

        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>所有权限的集合</returns>
        Task<IEnumerable<CreatePermission>> GetAll();

        /// <summary>
        /// 根据主键ID获取权限
        /// </summary>
        /// <param name="id">要获取的权限的主键ID</param>
        /// <returns>指定主键ID的权限实体</returns>
        Task<CreatePermission> GetById(int id);



        
    }
}
