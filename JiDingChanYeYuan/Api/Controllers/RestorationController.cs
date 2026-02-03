using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JiDingChanYeYuan.Application.Services.RestorationService;
using JiDingChanYeYuan.Application.DTOs.RestorationDTO;

namespace JiDingChanYeYuan.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class RestorationController : ControllerBase
    {
        private readonly IRestorationAppService _restorationAppService;
        public RestorationController(IRestorationAppService restorationAppService)
        {
            _restorationAppService = restorationAppService;
        }

        /// <summary>
        /// 创建复原信息
        /// </summary>
        /// <param name="restoration">复原实体</param>
        /// <returns>异步任务</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateRestoration restoration)
        {
            try
            {
                var result = await _restorationAppService.Add(restoration);
                if (!result)
                {
                    return BadRequest("创建复原信息失败：数据库保存失败");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"服务器内部错误：{ex.Message}");
            }
        }

        /// <summary>
        /// 更新复原信息
        /// </summary>
        /// <param name="id">复原ID</param>
        /// <param name="restoration">复原实体</param>
        /// <returns>异步任务</returns>
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(UpdateRestoration restoration)
        {
            var result = await _restorationAppService.Update(restoration);
            if (!result)
            {
                return BadRequest("更新复原信息失败");
            }
            return Ok();
        }

        /// <summary>
        /// 删除复原信息
        /// </summary>
        /// <param name="id">复原ID</param>
        /// <returns>异步任务</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _restorationAppService.Delete(id);
            if (!result)
            {
                return BadRequest("删除复原信息失败");
            }
            return Ok();
        }

        /// <summary>
        /// 获取复原信息
        /// </summary>
        /// <param name="id">复原ID</param>
        /// <returns>复原实体</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var restoration = await _restorationAppService.GetById(id);
            if (restoration == null)
            {
                return NotFound("复原信息不存在");
            }
            return Ok(restoration);
        }

        /// <summary>
        /// 查询指定月份中哪些日期存在复原记录
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="month">月份（1-12）</param>
        [HttpGet]
        public async Task<IActionResult> GetMonthlyDays(int year, int month)
        {
            if (year <= 0 || month < 1 || month > 12)
            {
                return BadRequest("年月参数不合法");
            }

            var days = await _restorationAppService.GetRestorationDaysOfMonthAsync(year, month);
            return Ok(days);
        }

        /// <summary>
        /// 查询指定日期的复原记录列表
        /// </summary>
        /// <param name="date">日期（yyyy-MM-dd）</param>
        [HttpGet]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            var list = await _restorationAppService.GetByDateAsync(date);
            return Ok(list);
        }
    }
}
