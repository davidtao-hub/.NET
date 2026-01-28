namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 部品损坏记录实体类
    /// 记录设备部品的损坏情况
    /// </summary>
    public class PartDamage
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
        /// 外键：关联的员工ID（报告人，可选）
        /// </summary>
        public int? EmployeeId { get; set; }

        /// <summary>
        /// 部品名称（必填）
        /// </summary>
        public string PartName { get; set; }

        /// <summary>
        /// 部品料号（可选）
        /// </summary>
        public string? PartNumber { get; set; }

        /// <summary>
        /// 损坏描述（必填）
        /// </summary>
        public string DamageDescription { get; set; }

        /// <summary>
        /// 报告人姓名（必填）
        /// </summary>
        public string Reporter { get; set; }

        /// <summary>
        /// 报告日期
        /// </summary>
        public DateTime ReportDate { get; set; }

        /// <summary>
        /// 是否已还原
        /// </summary>
        public bool IsRestored { get; set; } = false;

        /// <summary>
        /// 还原日期
        /// </summary>
        public DateTime RestoredDate { get; set; }

        /// <summary>
        /// 还原说明
        /// </summary>
        public string? RestoreNotes { get; set; }

        // 导航属性

        /// <summary>
        /// 关联的机器
        /// </summary>
        public virtual Machine Machine { get; set; }

        /// <summary>
        /// 关联的员工（报告人）
        /// </summary>
        public virtual Employee Employee { get; set; }



        #region 内部规范数据

        /// <summary>
        /// 部品损坏记录
        /// </summary>
        /// <param name="partName">部品名称（必填）</param>
        /// <param name="partNumber">部品料号（可选）</param>
        /// <param name="damageDescription">损坏描述（必填）</param>
        /// <param name="reporter">报告人姓名（必填）</param>
        public PartDamage(string partName, string? partNumber, string damageDescription, string reporter)
        {
            PartName = partName;
            PartNumber = partNumber;
            DamageDescription = damageDescription;
            Reporter = reporter;
            ReportDate = DateTime.Now;
        }

        /// <summary>
        /// 还原部品损坏记录
        /// </summary>
        /// <param name="RestoreNotes"></param>
        public void RetrunPartDamage(string? RestoreNotes)
        {
            IsRestored = true;
            RestoredDate = DateTime.Now;
            this.RestoreNotes = RestoreNotes;
        }

        #endregion
    }

}
