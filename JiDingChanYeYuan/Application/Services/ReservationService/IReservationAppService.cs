using JiDingChanYeYuan.Application.DTOs.ReservationDTO;
using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;

namespace JiDingChanYeYuan.Application.Services.ReservationService
{
    /// <summary>
    /// 预约服务接口
    /// 定义预约相关的操作方法
    /// </summary>
    public interface IReservationAppService
    {
        /// <summary>
        /// 添加预约
        /// </summary>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务</returns>
        Task<bool> AddAsync(CreateReservation reservation);

        /// <summary>
        /// 删除预约
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>异步任务</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 获取所有预约
        /// </summary>
        /// <returns>异步任务，返回预约列表</returns>
        Task<IEnumerable<Reservation>> GetAllAsync();

        /// <summary>
        /// 根据ID获取预约
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>异步任务，返回预约实体</returns>
        Task<Reservation> GetByIdAsync(int id);

        
        /// <summary>
        /// 更新预约
        /// </summary>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务</returns>
        Task<bool> UpdateAsync(int Id,CreateReservation reservation);

        /// <summary>
        /// 检查预约冲突
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <param name="date">预约日期</param>
        /// <param name="timeSlot">时间段</param>
        /// <returns>冲突的时间段列表</returns>
        Task<List<string>> CheckConflictAsync(int machineId, DateTime date, string timeSlot);

        Task<List<CalendarDayReservationDto>> GetMonthlyReservationsAsync(int year, int month);

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="reservationId">预约ID</param>
        /// <param name="employeeId">员工ID</param>
        /// <returns>异步任务，返回操作结果</returns>
        Task<bool> CancelAsync(int reservationId, int employeeId);
    }
}
