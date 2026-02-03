using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Application.DTOs.RestorationDTO;
namespace JiDingChanYeYuan.Application.Services.RestorationService
{
    /// <summary>
    /// 复原记录应用服务接口
    /// </summary>
    public interface IRestorationAppService
    {
        /// <summary>
        /// 创建复原记录
        /// </summary>
        /// <param name="restoration">要创建的复原记录实体</param>
        Task<bool> Add(CreateRestoration restoration);

        /// <summary>
        /// 删除复原记录
        /// </summary>
        /// <param name="id">要删除的复原记录的主键ID</param>
        Task<bool> Delete(int id);  

        /// <summary>
        /// 更新复原记录
        /// </summary>
        /// <param name="restoration">要更新的复原记录实体</param>
        Task<bool> Update(UpdateRestoration restoration);

        /// <summary>
        /// 获取所有复原记录
        /// </summary>
        /// <returns>所有复原记录的集合</returns>
        Task<IEnumerable<Restoration>> GetAll();

        /// <summary>
        /// 根据主键ID获取复原记录
        /// </summary>
        /// <param name="id">要获取的复原记录的主键ID</param>
        /// <returns>指定主键ID的复原记录实体</returns>
        Task<CreateRestoration> GetById(int id);

        /// <summary>
        /// 查询指定月份的复原记录是否存在（仅返回有记录的日期）
        /// </summary>
        Task<List<DateTime>> GetRestorationDaysOfMonthAsync(int year, int month);

        /// <summary>
        /// 查询指定日期的复原记录列表
        /// </summary>
        Task<List<Restoration>> GetByDateAsync(DateTime date);

    }
}
