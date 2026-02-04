using JiDingChanYeYuan.DoMain.Entities;

namespace JiDingChanYeYuan.Application.DTOs.PartBorrowDTO
{
    
    public class PartBorrowDTO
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
        /// 关联的机器名称
        /// </summary>
        public string? MachineName { get; set; }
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
        public DateTime? ActualReturnDate { get; set; }

        /// <summary>
        /// 是否已归还
        /// </summary>
        public bool IsReturned { get; set; } = false;

        /// <summary>
        /// 归还备注
        /// </summary>
        public string? ReturnNotes { get; set; }

       
    }
}
