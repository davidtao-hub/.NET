namespace JiDingChanYeYuan.Application.DTOs.PartBorrowDTO
{
    public class CreatePartBorrow
    {
         /// <summary>
        /// 外键：关联的机器ID
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// 外键：关联的员工ID（借用人，可选）
        /// </summary>
        public int EmployeeId { get; set; }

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
        /// 预计归还日期
        /// </summary>
        public DateTime ExpectedReturnDate { get; set; }
    }
}
