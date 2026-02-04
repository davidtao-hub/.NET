using System.ComponentModel.DataAnnotations;

namespace JiDingChanYeYuan.Application.DTOs.MachineDTO
{
    /// <summary>
    /// 创建机器DTO
    /// 用于创建新机器时传递的参数
    /// </summary>
    public class CreateMachineDTO
    {
        [Required]
        /// <summary>
        /// 机器名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 机器状态
        /// </summary>
        public string Status { get; set; }

    }
}
