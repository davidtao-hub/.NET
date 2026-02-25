using System.ComponentModel.DataAnnotations;

namespace JiDingChanYeYuan.Application.DTOs.ReservationDTO
{
    public class CancelReservationDto
    {
        [Required]
        public int ReservationId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
    }
}
