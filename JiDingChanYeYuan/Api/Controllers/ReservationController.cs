using JiDingChanYeYuan.Application.DTOs.ReservationDTO;
using JiDingChanYeYuan.Application.Services.ReservationService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JiDingChanYeYuan.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {

        /// <summary>
        /// 预约控制器
        /// </summary>
        private readonly IReservationAppService _reservationAppService;

        public ReservationController(IReservationAppService reservationAppService)
        {
            _reservationAppService = reservationAppService;
        }


        /// <summary>
        /// 更新预约信息
        /// </summary>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务</returns>
        [HttpPut]
        public async Task<IActionResult> Update(int Id,CreateReservation reservation)
        {
             var result = await _reservationAppService.UpdateAsync(Id,reservation);
             if (!result)
             {
                 return BadRequest("更新预约信息失败");
             }
             return Ok();
        }

        /// <summary>
        /// 删除预约信息
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>异步任务</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _reservationAppService.DeleteAsync(id);
            if (!result)
            {
                return BadRequest("删除预约信息失败");
            }
            return Ok();
        }

        /// <summary>
        /// 获取预约信息
        /// </summary>
        /// <param name="id">预约ID</param>
        /// <returns>预约实体</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var reservation = await _reservationAppService.GetByIdAsync(id);
            return Ok(reservation);
        }

        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="input">取消预约请求数据</param>
        /// <returns>操作结果</returns>
        [HttpPost]
        public async Task<IActionResult> Cancel([FromBody] CancelReservationDto input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _reservationAppService.CancelAsync(input.ReservationId, input.EmployeeId);
                if (!result)
                {
                    return BadRequest("取消预约失败");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取所有预约信息
        /// </summary>
        /// <returns>预约实体列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reservations = await _reservationAppService.GetAllAsync();
            return Ok(reservations);
        }

        /// <summary>
        /// 创建预约信息
        /// </summary>
        /// <param name="reservation">预约实体</param>
        /// <returns>异步任务</returns>
        [HttpPost]
        public async Task<IActionResult> Create(CreateReservation reservation)
        {
            try
            {
                if (reservation == null)
                {
                    return BadRequest("提交的预约数据为空");
                }

                var result = await _reservationAppService.AddAsync(reservation);
                if (!result)
                {
                    return BadRequest("创建预约失败：保存到数据库时出错");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // 打印详细异常，方便 IIS 日志查看
                Console.WriteLine($"Create Reservation Error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, $"服务器内部错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 检查预约冲突
        /// </summary>
        /// <param name="input">检查参数</param>
        /// <returns>冲突列表</returns>
        [HttpPost]
        public async Task<IActionResult> CheckConflict([FromBody] CheckConflictDto input)
        {
            var conflicts = await _reservationAppService.CheckConflictAsync(input.MachineId, input.Date, input.TimeSlot);
            return Ok(conflicts);
        }

        /// <summary>
        /// 获取月预约信息
        /// </summary>
        /// <param name="year">预约年</param>
        /// <param name="month">预约月</param>
        /// <returns>预约实体列表</returns>
        [HttpGet]
        public async Task<IActionResult> GetMonthlyCalendar(int year, int month)
        {
            var data = await _reservationAppService.GetMonthlyReservationsAsync(year, month);
            return Ok(data);
        }


    }
}
