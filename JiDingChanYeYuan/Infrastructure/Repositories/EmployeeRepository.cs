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

        // 获取所有员工
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToArrayAsync();
        }

        // 根据ID获取员工
        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        // 添加员工
        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        // 更新员工
        public async Task UpdateAsync(Employee employee)
        {
             _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        // 删除员工
        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
}
