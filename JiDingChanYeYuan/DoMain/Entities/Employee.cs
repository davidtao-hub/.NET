namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 员工实体类
    /// 表示产业园的员工信息
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// 员工号，工号，主键ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 员工姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 员工邮箱
        /// </summary>
        public string EmpEmail { get; set; }

       
        /// <summary>
        /// 所属部门
        /// </summary>
        public int GroupID { get; set; }
        public int PositionID { get; set; }



        // 导航属性

        /// <summary>
        /// 该员工的预约记录集合
        /// </summary>
        public virtual ICollection<Reservation> Reservations { get; set; }

        /// <summary>
        /// 该员工的复原记录集合
        /// </summary>
        public virtual ICollection<Restoration> Restorations { get; set; }

        /// <summary>
        /// 该员工报告的部品损坏记录集合
        /// </summary>
        public virtual ICollection<PartDamage> PartDamages { get; set; }

        /// <summary>
        /// 该员工的部品拆借记录集合
        /// </summary>
        public virtual ICollection<PartBorrow> PartBorrows { get; set; }

        /// <summary>
        /// 管理员权限
        /// </summary>
        public virtual Permission Permissions { get; set; } 
    }
}
