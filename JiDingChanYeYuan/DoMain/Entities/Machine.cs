using System.Net;

namespace JiDingChanYeYuan.DoMain.Entities
{
    /// <summary>
    /// 机器设备实体类
    /// 表示产业园中的各种机器设备
    /// </summary>
    public class Machine
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 机器名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 机器状态（如：可预约、不可预约、维护中、已预订）
        /// </summary>
        public string Status { get; set; }


        // 导航属性

        /// <summary>
        /// 该机器的预约记录集合
        /// </summary>
        public virtual ICollection<Reservation>? Reservations { get; set; }

        /// <summary>
        /// 该机器的复原记录集合
        /// </summary>
        public virtual ICollection<Restoration>? Restorations { get; set; }

        /// <summary>
        /// 该机器的部品损坏记录集合
        /// </summary>
        public virtual ICollection<PartDamage>? PartDamages { get; set; }

        /// <summary>
        /// 该机器的部品拆借记录集合
        /// </summary>
        public virtual ICollection<PartBorrow>? PartBorrows { get; set; }


        #region 内部规范数据

        /// <summary>
        /// 默认机器初始状态为-可预约
        /// </summary>
        /// <param name="name">机器名称</param>
        public Machine(string name, string status = "可预约")
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new Exception("机器名称请正确填写");
            }
            Name = name;
            Status = status;
        }

        /// <summary>
        /// 机器状态修改
        /// </summary>
        /// <param name="status"></param>
        public void ReviseMachineStatus(string status)
        {
            // 可预约、不可预约、维护中、已预订
            switch (status)
            {
                case "可预约":
                case "不可预约":
                case "维护中":
                case "已预订":
                    this.Status = status;
                    break;
                default:
                    throw new Exception("机器状态请正确填写");
            }
        }
        #endregion
    }
}
