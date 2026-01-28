using JiDingChanYeYuan.DoMain.Entities;

namespace JiDingChanYeYuan.Application.DTOs.MachineDTO
{
    public class MachinesDTO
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
    }
}
