using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 权限管理仓储实现类
    /// </summary>
    public class PermissionRepository : IPermissionRepository
    {
        private readonly MyDbContext _context;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public PermissionRepository(MyDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permission">要添加的权限实体</param>       
        public async Task Add(Permission permission)
        {
            await _context.Permissions.AddAsync(permission);
        }

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="id">要删除的权限的主键ID</param>
        public async Task Delete(Permission permission)
        {
            _context.Permissions.Remove(permission);
        }

        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>所有权限的集合</returns>
        public async Task<IEnumerable<Permission>> GetAll()
        {
            return await _context.Permissions.ToListAsync();
        }

        /// <summary>
        /// 根据主键ID获取权限
        /// </summary>
        /// <param name="id">要获取的权限的主键ID</param>
        /// <returns>指定主键ID的权限实体</returns>
        public async Task<Permission> GetById(int id)
        {
            return await _context.Permissions.FindAsync(id);
        }

        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="permission">要更新的权限实体</param>
        public async Task Update(Permission permission)
        {
              _context.Permissions.Update(permission);
        }

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>如果保存成功则返回true，否则返回false</returns>
        public async Task<bool> SaveChanges()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
