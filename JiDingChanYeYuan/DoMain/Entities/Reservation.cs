namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 机器预约记录实体类
    /// 记录用户对机器的预约信息
    /// </summary>
    public class Reservation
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
        public int EmployeeId { get; set; }

        // 导航属性

        /// <summary>
        /// 关联的机器
        /// </summary>
        public virtual Machine Machine { get; set; }

        /// <summary>
        /// 关联的员工（使用人）
        /// </summary>
        public virtual Employee Employee { get; set; }

        /// <summary>
        /// 客户名称（必填）
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// 预约日期（必填）
        /// </summary>
        public DateTime ReservationDate { get; set; }

        /// <summary>
        /// 使用时间段（如：9:00-12:00）
        /// </summary>
        public string? TimeSlot { get; set; }

        /// <summary>
        /// 预约用户 默认当前登录账号
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 使用目的（可选）
        /// </summary>
        public string Purpose { get; set; }

        /// <summary>
        /// 是否已取消预约
        /// </summary>
        public bool IsCanceled { get; set; } = false;

        /// <summary>
        /// 预约创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>
        public string? CancelReason { get; private set; }

        /// <summary>
        /// 取消时间
        /// </summary>
        public DateTime? CanceledAt { get; private set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime? LastUpdatedAt { get; private set; }

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="reason">取消原因</param>
        public void Cancel(string reason = "用户主动取消")
        {
            if (IsCanceled) return;

            if (ReservationDate.Date < DateTime.Today)
                throw new Exception("已过期的预约不能取消");

            IsCanceled = true;
            CancelReason = reason;
            CanceledAt = DateTime.Now;
            LastUpdatedAt = DateTime.Now;
        }

        // 新增：无参构造函数（EF Core 识别）
        private Reservation()
        {
        }
        #region 内部规范数据
        /// <summary>
        /// 创建预约
        /// </summary>
        public Reservation(int machineId, int employeeId, string customerName, string userName,
                           DateTime reservationDate, string? timeSlot, string purpose)
        {
            // 校验必填参数
            if (machineId <= 0)
                throw new ArgumentException("机器ID必须大于0", nameof(machineId));
            if (employeeId <= 0)
                throw new ArgumentException("员工ID必须大于0", nameof(employeeId));
            if (string.IsNullOrEmpty(customerName))
                throw new ArgumentException("客户名称不能为空", nameof(customerName));
            if (reservationDate < DateTime.Today)
                throw new ArgumentException("预约日期不能是过去的时间", nameof(reservationDate));

            MachineId = machineId;
            EmployeeId = employeeId; // 赋值外键（关键修复）
            CustomerName = customerName;
            UserName = userName;
            ReservationDate = reservationDate;
            TimeSlot = timeSlot;
            Purpose = purpose;
            IsCanceled = false; // 初始值改为未取消（关键修复）
            CreatedAt = DateTime.Now;
        }




        /// <summary>
        /// 修改预约信息
        /// </summary>
        /// 
        ///reservation.MachineId, reservation.CustomerName, reservation.UserName, reservation.ReservationDate, reservation.TimeSlot, reservation.Purpose
        public void Update(int machineId,string customerName, string userName,
                          DateTime reservationDate, string? timeSlot, string purpose)
        {
            if (IsCanceled) // 已取消则不能修改（修复判断条件）
                throw new InvalidOperationException("预约已取消，无法修改");
            
            if (string.IsNullOrEmpty(customerName))
                throw new ArgumentException("客户名称不能为空", nameof(customerName));

            if (reservationDate < DateTime.Today)
                throw new ArgumentException("预约日期不能是过去的时间", nameof(reservationDate));
            this.MachineId = machineId;
            CustomerName = customerName;
            UserName = userName;
            ReservationDate = reservationDate;
            TimeSlot = timeSlot;
            Purpose = purpose;
            LastUpdatedAt = DateTime.Now;
        }


        /// <summary>
        /// 验证预约是否冲突
        /// </summary>
        public bool ConflictsWith(Reservation other)
        {
            if (MachineId != other.MachineId)
                return false;

            if (IsCanceled) // 已取消的预约不参与冲突判断（修复逻辑）
                return false;

            if (ReservationDate.Date != other.ReservationDate.Date)
                return false;

            return TimeSlot == other.TimeSlot;
        }

        #endregion
    }
}
