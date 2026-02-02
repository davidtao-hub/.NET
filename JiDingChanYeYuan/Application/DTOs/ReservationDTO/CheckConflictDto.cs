using System;

namespace JiDingChanYeYuan.Application.DTOs.ReservationDTO
{
    public class CheckConflictDto
    {
        public int MachineId { get; set; }
        public DateTime Date { get; set; }
        public string TimeSlot { get; set; }
    }
}