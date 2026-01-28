using JiDingChanYeYuan.DoMain.Entities;
using System.ComponentModel.DataAnnotations;

namespace JiDingChanYeYuan.Application.DTOs.ReservationDTO
{
    public class CreateReservation
    {
        /// <summary>
        /// 外键：关联的机器ID
        /// </summary>
        [Required]
        public int MachineId { get; set; }


        /// <summary>
        /// 关联的员工Id（使用人）
        /// </summary>
        [Required]
        public int EmployeeId { get; set; }


        /// <summary>
        /// 客户名称（必填）
        /// </summary>
        [Required]
        public string CustomerName { get; set; }

        /// <summary>
        /// 预约日期（必填）
        /// </summary>
        [Required]
        public DateTime ReservationDate { get; set; }

        /// <summary>
        /// 使用时间段（如：9:00-12:00）
        /// </summary>
        public string? TimeSlot { get; set; }

        /// <summary>
        /// 预约用户 默认当前登录账号
        /// </summary>
        [Required]
        public string UserName { get; set; }

        /// <summary>
        /// 使用目的（可选）
        /// </summary>
        [Required]
        public string Purpose { get; set; }
    }
}
