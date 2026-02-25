using System;
using System.Collections.Generic;

namespace JiDingChanYeYuan.Application.DTOs.ReservationDTO
{
    public class CalendarDayReservationDto
    {
        public DateTime Date { get; set; }
        public List<CalendarMachineReservationsDto> Machines { get; set; } = new List<CalendarMachineReservationsDto>();
    }

    public class CalendarMachineReservationsDto
    {
        public int MachineId { get; set; }
        public string MachineName { get; set; }
        public List<CalendarTimeSlotDto> TimeSlots { get; set; } = new List<CalendarTimeSlotDto>();
    }

    public class CalendarTimeSlotDto
    {
        public int ReservationId { get; set; }
        public int EmployeeId { get; set; }
        public string TimeSlot { get; set; }
        public string UserName { get; set; }
    }
}

