namespace JiDingChanYeYuan.Application.DTOs.PartDamageDTO
{
    /// <summary>
    /// 创建部品损坏记录DTO
    /// </summary>
    public class CreatePartDamageDTO
    {
        /// <summary>
        /// 外键：关联的员工ID（报告人，可选）
        /// </summary>
        public int? EmployeeId { get; set; }
        /// <summary>
        /// 外键：关联的机器ID
        /// </summary>
        public int MachineId { get; set; }
        /// <summary>
        /// 部品名称
        /// </summary>
        public string PartName { get; set; }
        /// <summary>
        /// 部品编号（可选）
        /// </summary>
        public string PartNumber { get; set; }
        /// <summary>
        /// 损坏描述
        /// </summary>
        public string DamageDescription { get; set; }
        /// <summary>
        /// 损坏日期
        /// </summary>
        public DateTime DamageDate { get; set; }
        /// <summary>
        /// 报告人姓名
        /// </summary>
        public string Reporter { get; set; }
    }
}
