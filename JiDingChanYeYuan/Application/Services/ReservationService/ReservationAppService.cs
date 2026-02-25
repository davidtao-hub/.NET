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

        /// <summary>
        /// 检查预约冲突
        /// </summary>
        public async Task<List<string>> CheckConflictAsync(int machineId, DateTime date, string timeSlot)
        {
            var allReservations = await _reservationRepository.GetAllAsync();
            var targetDate = date.Date;

            // 筛选同机器、同日期的有效预约
            var existingReservations = allReservations
                .Where(r => r.MachineId == machineId && r.ReservationDate.Date == targetDate && !r.IsCanceled)
                .ToList();

            var conflicts = new List<string>();
            TimeSpan newStart, newEnd;

            try
            {
                (newStart, newEnd) = ParseTimeSlot(timeSlot);
            }
            catch
            {
                // 如果输入格式错误，无法检测冲突，直接返回空（或者抛出异常）
                return conflicts;
            }

            foreach (var res in existingReservations)
            {
                if (string.IsNullOrEmpty(res.TimeSlot)) continue;

                try
                {
                    var (existStart, existEnd) = ParseTimeSlot(res.TimeSlot);
                    
                    // 检查时间段是否重叠
                    // 重叠条件：!(End1 <= Start2 || Start1 >= End2)
                    // 即：End1 > Start2 && Start1 < End2
                    if (existEnd > newStart && existStart < newEnd)
                    {
                        conflicts.Add(res.TimeSlot);
                    }
                }
                catch
                {
                    // 忽略数据库中格式错误的数据
                    continue;
                }
            }

            return conflicts;
        }

        private (TimeSpan, TimeSpan) ParseTimeSlot(string slot)
        {
            if (slot == "全天") return (TimeSpan.Zero, new TimeSpan(23, 59, 59));
            if (slot == "上午") return (TimeSpan.Zero, new TimeSpan(12, 0, 0));
            if (slot == "下午") return (new TimeSpan(12, 0, 0), new TimeSpan(23, 59, 59));

            var parts = slot.Split('-');
            if (parts.Length != 2) throw new FormatException("Invalid TimeSlot format");
            return (TimeSpan.Parse(parts[0]), TimeSpan.Parse(parts[1]));
        }

        /// <summary>
        /// 获取月预约信息
        /// </summary>
        /// <param name="year">预约年</param>
        /// <param name="month">预约月</param>
        /// <returns>预约实体列表</returns>
        public async Task<List<CalendarDayReservationDto>> GetMonthlyReservationsAsync(int year, int month)
        {
            var allReservations = await _reservationRepository.GetAllAsync();

            var filtered = allReservations
                .Where(r => !r.IsCanceled && r.ReservationDate.Year == year && r.ReservationDate.Month == month)
                .ToList();

            var grouped = filtered
                .GroupBy(r => r.ReservationDate.Date)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var dayDto = new CalendarDayReservationDto
                    {
                        Date = g.Key
                    };

                    var machineGroups = g
                        .GroupBy(r => r.MachineId)
                        .OrderBy(mg => mg.Key);

                    foreach (var mg in machineGroups)
                    {
                        var machineName = mg.FirstOrDefault()?.Machine?.Name ?? $"机器{mg.Key}";
                        var timeSlots = mg
                            .Where(r => !string.IsNullOrWhiteSpace(r.TimeSlot))
                            .Select(r => new CalendarTimeSlotDto
                            {
                                ReservationId = r.Id,
                                EmployeeId = r.EmployeeId,
                                TimeSlot = r.TimeSlot!,
                                UserName = r.UserName
                            })
                            .OrderBy(t => t.TimeSlot)
                            .ToList();

                        dayDto.Machines.Add(new CalendarMachineReservationsDto
                        {
                            MachineId = mg.Key,
                            MachineName = machineName,
                            TimeSlots = timeSlots
                        });
                    }

                    return dayDto;
                })
                .ToList();

            return grouped;
        }

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="reservationId">预约ID</param>
        /// <param name="employeeId">员工ID</param>
        /// <returns>异步任务，返回操作结果</returns>
        public async Task<bool> CancelAsync(int reservationId, int employeeId)
        {
            var reservation = await _reservationRepository.GetByIdAsync(reservationId);
            if (reservation == null)
            {
                throw new Exception("预约不存在");
            }

            if (reservation.EmployeeId != employeeId)
            {
                throw new Exception("无权取消他人的预约");
            }

            if (reservation.IsCanceled)
            {
                throw new Exception("该预约已取消");
            }

            // 更新状态
            reservation.Cancel();
            
            await _reservationRepository.UpdateAsync(reservation);
            return await _reservationRepository.SaveChangesAsync();
        }

    }
}
