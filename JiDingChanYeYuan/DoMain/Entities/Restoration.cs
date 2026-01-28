namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 机器复原记录实体类
    /// 记录机器使用后的复原情况
    /// </summary>
    public class Restoration
    {

        /// <summary>
        /// 主键ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 外键：关联的机器ID
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// 外键：关联的员工ID（使用人，可选）
        /// </summary>
        public int? EmployeeId { get; set; }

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
        /// 记录创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性

        /// <summary>
        /// 关联的机器
        /// </summary>
        public virtual ICollection<Machine> Machine { get; set; }

        /// <summary>
        /// 关联的员工
        /// </summary>
        public virtual Employee Employee { get; set; }



        #region 内部数据规范
        /// <summary>
        /// 私有构造函数，供 EF Core 使用
        /// </summary>
        private Restoration() { }

        /// <summary>
        /// 构造函数
        /// 初始化复原记录实体类的实例
        /// </summary>
        /// <param name="machine">关联的机器（必填）</param>
        /// <param name="employee">关联的员工（可选）</param>
        /// <param name="userName">使用人姓名（必填）</param>
        /// <param name="restorationDate">复原日期（必填）</param>
        /// <param name="softwareSystemRetrun">软件系统设定回复</param>
        /// <param name="nozzleRetrun">吸嘴归位</param>
        /// <param name="networkCableRetrun">网线异动回复</param>
        /// <param name="homeAppliancesRetrun">电脑/空压机/空调归位</param>
        /// <param name="voltageStabilizerRetrun">稳压器/门窗灯</param>
        /// <param name="toolRetrun">工具归位整理</param>
        /// <param name="documentFilling">使用文档填写 </param>
        /// <param name="problemsFound">发现的问题（如果有）</param>
        /// <param name="notes">其他备注信息</param>
        public Restoration(IEnumerable<Machine> machine, Employee? employee, string userName, DateTime restorationDate, bool softwareSystemRetrun, bool nozzleRetrun, bool networkCableRetrun, bool homeAppliancesRetrun, bool voltageStabilizerRetrun, bool toolRetrun, bool documentFilling, string problemsFound, string? notes)
        {
            if (machine == null)
            {
                throw new ArgumentNullException(nameof(machine), "关联的机器不能为空");
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("使用人姓名请正确填写", nameof(userName));
            }

            Machine = new List<Machine>(machine);
            Employee = employee;
            UserName = userName;
            RestorationDate = restorationDate;
            SoftwareSystemRetrun = softwareSystemRetrun;
            NozzleRetrun = nozzleRetrun;
            NetworkCableRetrun = networkCableRetrun;
            HomeAppliancesRetrun = homeAppliancesRetrun;
            VoltageStabilizerRetrun = voltageStabilizerRetrun;
            ToolRetrun = toolRetrun;
            DocumentFilling = documentFilling;
            ProblemsFound = problemsFound;
            Notes = notes;
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// 更新复原记录
        /// </summary>
        /// <param name="machine">关联的机器（必填）</param>
        /// <param name="employee">关联的员工（可选）</param>
        /// <param name="userName">使用人姓名（必填）</param>
        /// <param name="restorationDate">复原日期（必填）</param>
        /// <param name="softwareSystemRetrun">软件系统设定回复</param>
        /// <param name="nozzleRetrun">吸嘴归位</param>
        /// <param name="networkCableRetrun">网线异动回复</param>
        /// <param name="homeAppliancesRetrun">电脑/空压机/空调归位</param>
        /// <param name="voltageStabilizerRetrun">稳压器/门窗灯</param>
        /// <param name="toolRetrun">工具归位整理</param>
        /// <param name="documentFilling">使用文档填写 </param>
        /// <param name="problemsFound">发现的问题（如果有）</param>
        public void Update(IEnumerable<Machine> machine, Employee? employee, string userName, DateTime restorationDate, bool softwareSystemRetrun, bool nozzleRetrun, bool networkCableRetrun, bool homeAppliancesRetrun, bool voltageStabilizerRetrun, bool toolRetrun, bool documentFilling, string problemsFound, string? notes)
        {
            if (machine == null)
            {
                throw new ArgumentNullException(nameof(machine), "关联的机器不能为空");
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("使用人姓名请正确填写", nameof(userName));
            }

            Machine.Clear();
            foreach (var m in machine)
            {
                Machine.Add(m);
            }
            Employee = employee;
            UserName = userName;
            RestorationDate = restorationDate;
            SoftwareSystemRetrun = softwareSystemRetrun;
            NozzleRetrun = nozzleRetrun;
            NetworkCableRetrun = networkCableRetrun;
            HomeAppliancesRetrun = homeAppliancesRetrun;
            VoltageStabilizerRetrun = voltageStabilizerRetrun;
            ToolRetrun = toolRetrun;
            DocumentFilling = documentFilling;
            ProblemsFound = problemsFound;
            Notes = notes;
        }
        #endregion
    }
}
