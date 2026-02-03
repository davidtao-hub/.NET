using JiDingChanYeYuan.DoMain.Entities;

namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 复原记录仓储接口
    /// </summary>
    public interface IRestorationRepository
    {
        /// <summary>
        /// 添加复原记录
        /// </summary>
        /// <param name="restoration">要添加的复原记录实体</param>
        Task Add(Restoration restoration);
        

        /// <summary>
        /// 删除复原记录
        /// </summary>
        /// <param name="id">要删除的复原记录的主键ID</param>
        Task Delete(Restoration restoratio);


        /// <summary>
        /// 更新复原记录
        /// </summary>
        /// <param name="restoration">要更新的复原记录实体</param>
        Task Update(Restoration restoration);

        /// <summary>
        /// 获取所有复原记录
        /// </summary>
        /// <returns>所有复原记录的集合</returns>
        Task<IEnumerable<Restoration>> GetAll();

        /// <summary>
        /// 根据主键ID获取复原记录
        /// </summary>
        /// <param name="id">复原记录的主键ID</param>
        /// <returns>对应的复原记录实体</returns>
        Task<Restoration> GetById(int id);

        /// <summary>
        /// 保存所有更改
        /// </summary>
        Task<bool> SaveChanges(); 

        /// <summary>
        /// 检查复原记录是否存在
        /// </summary>
        /// <param name="id">要检查的复原记录的主键ID</param>
        /// <returns>如果存在则返回true，否则返回false</returns>
        Task<bool> Exists(int id);

        /// <summary>
        /// 获取所有关联的机器
        /// </summary>
        /// <param name="id">复原记录的主键ID</param>
        /// <returns>所有关联的机器的集合</returns>
        Task<IEnumerable<Machine>> GetMachines(int id);

        /// <summary>
        /// 获取指定月份内所有复原记录日期
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="month">月份（1-12）</param>
        Task<List<DateTime>> GetRestorationDatesByMonthAsync(int year, int month);

        /// <summary>
        /// 获取指定日期的复原记录
        /// </summary>
        /// <param name="date">日期</param>
        Task<List<Restoration>> GetByDateAsync(DateTime date);

    }
}
