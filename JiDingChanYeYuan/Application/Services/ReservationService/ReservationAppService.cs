using JiDingChanYeYuan.Application.DTOs.ReservationDTO;
using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;

namespace JiDingChanYeYuan.Application.Services.ReservationService
{
    /// <summary>
    /// 预约应用服务实现类
    /// 实现了预约相关的应用服务操作
    /// </summary>
    public class ReservationAppService : IReservationAppService
    {

        /// <summary>
        /// 预约应用服务构造函数
        /// </summary>
        /// <param name="reservationRepository">预约存储库接口实例</param>
        private readonly IReservationRepository _reservationRepository;
        public ReservationAppService(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }
        /// <summary>
        /// 添加预约
        /// </summary>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务，返回添加结果（成功/失败）</returns>
        public async Task<bool> AddAsync(CreateReservation reservation)
        {
            var reservationEntity = new Reservation
            (
                 reservation.MachineId,
                 reservation.EmployeeId,
                 reservation.CustomerName,
                 reservation.UserName,
                 reservation.ReservationDate,
                 reservation.TimeSlot,
                 reservation.Purpose
            );
            await _reservationRepository.AddAsync(reservationEntity);
            return await _reservationRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 删除预约
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>异步任务，返回删除结果（成功/失败）</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _reservationRepository.GetByIdAsync(id);
            if (result == null)
            {
                throw new Exception("预约Id失效");
            }
            await _reservationRepository.DeleteAsync(id);
            return await _reservationRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 获取所有预约
        /// </summary>
        /// <returns>异步任务，返回预约实体列表</returns>
        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            var reservations = await _reservationRepository.GetAllAsync();
            if (reservations == null)
            {
                throw new Exception("预约列表为空");
            }
            return reservations;
        }
        /// <summary>
        /// 根据ID获取预约详情
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>异步任务，返回预约实体</returns> 
        public async Task<Reservation> GetByIdAsync(int id)
        {
            var result = await _reservationRepository.GetByIdAsync(id);
            if (result == null)
            {
                throw new Exception("预约Id失效");
            }
            return result;
        }
        

        /// <summary>
        /// 更新预约信息
        /// </summary>
        /// <param name="Id">预约ID</param>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务，返回更新结果（成功/失败）</returns>
        public async Task<bool> UpdateAsync(int Id,CreateReservation reservation)
        {
            var result = await _reservationRepository.GetByIdAsync(Id);
            if (result == null)
            {
                throw new Exception("预约Id失效");
            }

            result.Update(reservation.MachineId, reservation.CustomerName, reservation.UserName, reservation.ReservationDate, reservation.TimeSlot, reservation.Purpose);

            await _reservationRepository.UpdateAsync(result);
            return await _reservationRepository.SaveChangesAsync();
        }

    }
}
