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
            var result = await _restorationAppService.Add(restoration);
            if (!result)
            {
                return BadRequest("创建复原信息失败");
            }
            return Ok();
        }

        /// <summary>
        /// 更新复原信息
        /// </summary>
        /// <param name="id">复原ID</param>
        /// <param name="restoration">复原实体</param>
        /// <returns>异步任务</returns>
        [HttpPut("{id}")]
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
    }
}
