namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 部品拆借记录实体类
    /// 记录设备部品的拆借情况
    /// </summary>
    public class PartBorrow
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
        /// 外键：关联的员工ID（借用人，可选）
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
        /// 拆借原因（必填）
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 借用人姓名（必填）
        /// </summary>
        public string Borrower { get; set; }

        /// <summary>
        /// 借用日期
        /// </summary>
        public DateTime BorrowDate { get; set; }

        /// <summary>
        /// 预计归还日期
        /// </summary>
        public DateTime ExpectedReturnDate { get; set; }

        /// <summary>
        /// 实际归还日期
        /// </summary>
        public DateTime ActualReturnDate { get; set; }

        /// <summary>
        /// 是否已归还
        /// </summary>
        public bool IsReturned { get; set; } = false;

        /// <summary>
        /// 归还备注
        /// </summary>
        public string? ReturnNotes { get; set; }

        // 导航属性

        /// <summary>
        /// 关联的机器
        /// </summary>
        public virtual Machine Machine { get; set; }

        /// <summary>
        /// 关联的员工（借用人）
        /// </summary>
        public virtual Employee Employee { get; set; }


        #region 内部规范数据

        /// <summary>
        /// 开始拆借
        /// </summary>
        /// <param name="employeeId">关联的员工ID（借用人，可选）</param>
        /// <param name="machineId">关联的机器ID（必填）</param>
        /// <param name="partName">部品名称（必填）</param>
        /// <param name="partNumber">部品料号（选填）</param>
        /// <param name="reason">拆借原因（必填）</param>
        /// <param name="borrower">借用人姓名（必填）</param>
        /// <param name="borrowDate">借用日期</param>
        /// <param name="expectedReturnDate">预计归还日期（必填）</param>
        public PartBorrow(int? employeeId,int machineId,string partName, string? partNumber, string reason, string borrower, DateTime expectedReturnDate)
        {
            EmployeeId = employeeId;
            MachineId = machineId;
            PartName = partName;
            PartNumber = partNumber;
            Reason = reason;
            Borrower = borrower;
            BorrowDate = DateTime.Now;
            ExpectedReturnDate = expectedReturnDate;
        }


        /// <summary>
        ///  归还部品
        /// </summary>
        /// <param name="ReturnNotes">归还备注</param>
        public void RetrunPartBorrow(string? ReturnNotes)
        {
            if (this.IsReturned)
            {
                throw new InvalidOperationException("部品已归还，不能重复归还。");
            }
            this.ActualReturnDate = DateTime.Now;
            this.IsReturned = true;
            this.ReturnNotes = ReturnNotes;
        }

        /// <summary>
        /// 更新部品拆借记录
        /// </summary>
        /// <param name="employeeId">关联的员工ID（借用人，可选）</param>
        /// <param name="machineId">关联的机器ID（必填）</param>
        /// <param name="partName">部品名称（必填）</param>
        /// <param name="partNumber">部品料号（选填）</param>
        /// <param name="reason">拆借原因（必填）</param>
        /// <param name="borrower">借用人姓名（必填）</param>
        /// <param name="expectedReturnDate">预计归还日期（必填）</param>
        public void UpdatePartBorrow(int? employeeId,int machineId,string partName, string? partNumber, string reason, string borrower, DateTime expectedReturnDate)
        {
            EmployeeId = employeeId;
            MachineId = machineId;
            PartName = partName;
            PartNumber = partNumber;
            Reason = reason;
            Borrower = borrower;
            ExpectedReturnDate = expectedReturnDate;
        }
        #endregion
    }

}
