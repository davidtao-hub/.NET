using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.Infrastructure.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace JiDingChanYeYuan.Infrastructure.Repositories
{
    /// <summary>
    /// 员工仓储实现类
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {

        private readonly MyDbContext _context;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context">数据库上下文</param>
        public EmployeeRepository(MyDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// 添加员工
        /// </summary>
        /// <param name="employee">员工实体</param>
        /// <returns>异步任务</returns>
        public async Task Add(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 删除员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>异步任务</returns>
        public async Task Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

      
        /// <summary>
        /// 检查员工是否存在
        /// </summary>
        /// <param name="id">要检查的员工的主键ID</param>
        /// <returns>如果存在则返回true，否则返回false</returns>
        public async Task<bool> Exists(int id)    
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }

        /// <summary>
        /// 删除员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>异步任务</returns>
        public async Task Delete(Employee employee)
        {
                _context.Employees.Remove(employee);
        }


        /// <summary>
        /// 获取所有员工
        /// </summary>
        /// <returns>员工实体列表</returns>
        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await _context.Employees.ToListAsync();
        }

        /// <summary>
        /// 根据ID获取员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>员工实体</returns>
        public async Task<Employee> GetById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        /// <summary>
        /// 根据ID获取员工
        /// </summary>
        /// <param name="id">员工ID</param>
        /// <returns>员工实体</returns>
        public async Task<Employee> GetPermissionById(int id)
        {
            return await _context.Employees.Include(e => e.Permissions).FirstOrDefaultAsync(e => e.Id == id);
        }

        /// <summary>
        /// 更新员工信息
        /// </summary>
        /// <param name="employee">要更新的员工实体</param>
        /// <returns>异步任务</returns>
        public async Task Update(Employee employee)
        {
            _context.Employees.Update(employee);
        }

        /// <summary>
        /// 保存所有更改
        /// </summary>
        /// <returns>异步任务</returns>
        public async Task<bool> SaveChanges()
        {
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
