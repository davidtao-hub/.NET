namespace JiDingChanYeYuan.Application.DTOs.RestorationDTO
{   /// <summary>
    /// 创建复原记录DTO
    /// </summary>
    public class UpdateRestoration
    {
        /// <summary>
        /// 主键ID（必填）
        /// </summary>
        public int Id { get; set; }
  /// <summary>
        /// 使用人姓名（必填）
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 复原日期（必填）
        /// </summary>
        public DateTime RestorationDate { get; set; }


        // 复原确认项（检查清单）

        /// <summary>
        /// 软件系统设定回复*
        /// </summary>
        /// 
        public bool SoftwareSystemRetrun { get; set; }

        /// <summary>
        /// 吸嘴归位
        /// </summary>
        public bool NozzleRetrun { get; set; }
        /// <summary>
        /// 网线异动回复
        /// </summary>
        public bool NetworkCableRetrun { get; set; }

        /// <summary>
        /// 电脑/空压机/空调归位
        /// </summary>
        public bool HomeAppliancesRetrun { get; set; }
        /// <summary>
        /// 稳压器/门窗灯
        /// </summary>
        public bool VoltageStabilizerRetrun { get; set; }
        /// <summary>
        /// 工具归位整理
        /// </summary>
        public bool ToolRetrun { get; set; }
        /// <summary>
        /// 使用文档填写 
        /// </summary>
        public bool DocumentFilling { get; set; }

        /// <summary>
        /// 发现的问题（如果有）
        /// </summary>
        public string? ProblemsFound { get; set; }

        /// <summary>
        /// 其他备注信息
        /// </summary>
        public string Notes { get; set; }

         /// <summary>
        /// 外键：关联的机器ID
        /// </summary>
        public ICollection<int> MachineId { get; set; } = new List<int>();

        /// <summary>
        /// 外键：关联的员工ID（使用人，可选）
        /// </summary>
        public int EmployeeId { get; set; }

     }
}