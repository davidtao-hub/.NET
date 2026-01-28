using JiDingChanYeYuan.Application.DTOs.PermissionDTO;
using JiDingChanYeYuan.DoMain.Interface;
using System.Linq;  
namespace JiDingChanYeYuan.Application.Services.PermissionService
{
    /// <summary>
    /// 权限服务实现类
    /// </summary>
    public class PermissionService : IPermissionService
    {
        /// <summary>
        /// 构造函数，初始化权限服务
        /// </summary>
        /// <param name="myDbContext">数据库上下文</param>
        private readonly IPermissionRepository _permissionRepository;
        private readonly IEmployeeRepository _employeeRepository;
        public PermissionService(IPermissionRepository permissionRepository, IEmployeeRepository employeeRepository)
        {
            _permissionRepository = permissionRepository;
            _employeeRepository = employeeRepository;
        }

        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permission">要添加的权限实体</param>
        public async Task<bool> Add(CreatePermission permission)
        {
            var permissionEntity = new DoMain.Entities.Permission
            (
                permission.EmployeeId,
                permission.Role
            );
            await _permissionRepository.Add(permissionEntity);
            return await _permissionRepository.SaveChanges();
        }
        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="id">要删除的权限的主键ID</param>
        public async Task<bool> Delete(int id)
        {
            var permission = await _permissionRepository.GetById(id);
            if (permission == null)
            {
                throw new Exception("权限不存在");
            }
            _permissionRepository.Delete(permission);
            return await _permissionRepository.SaveChanges();
        }
        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>所有权限的集合</returns>
        public async Task<IEnumerable<CreatePermission>> GetAll()
        {
            var permissionEntities = await _permissionRepository.GetAll();
            return permissionEntities.Select(p => new CreatePermission
            {
                Status = p.Status,
                EmployeeId = p.EmployeeId,
                Role = p.Role
            });
        }
        /// <summary>
        /// 根据主键ID获取权限
        /// </summary>
        /// <param name="id">权限的主键ID</param>
        /// <returns>对应的权限实体</returns>
        public async Task<CreatePermission> GetById(int id)
        {
            var permissionEntity = await _permissionRepository.GetById(id);
            if (permissionEntity == null)
            {
                throw new Exception("权限不存在");
            }
            return new CreatePermission
            {
                Status = permissionEntity.Status,
                EmployeeId = permissionEntity.EmployeeId,
                Role = permissionEntity.Role
            };
        }

        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="permission">要更新的权限实体</param>
        public async Task<bool> Update(UpdatePermission permission)
        {
            var employee = await _employeeRepository.GetPermissionById(permission.EmployeeId);
            if (employee == null)
            {
                throw new Exception("权限-人员不存在");
            }
            var permissionEntity = employee.Permissions;
            if (permissionEntity == null)
            {
                throw new Exception("权限不存在,请先创建");
            }
            permissionEntity.RevisePermission(permission.Role, permission.Status);
            return await _permissionRepository.SaveChanges();
        }
    }
}
