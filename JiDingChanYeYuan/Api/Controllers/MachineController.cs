using JiDingChanYeYuan.Application.DTOs.MachineDTO;
using JiDingChanYeYuan.Application.Services.MachineService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.WebApiCompatShim;

namespace JiDingChanYeYuan.Api.Controllers
{
    /// <summary>
    /// 机器控制器
    /// 处理与机器相关的HTTP请求
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MachineController : ControllerBase
    {
        private readonly IMachineAppService _machineAppService;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="machineAppService">机器应用服务</param>
        public MachineController(IMachineAppService machineAppService)
        {
            _machineAppService = machineAppService;
        }
        

        /// <summary>
        /// 创建新机器
        /// </summary>
        /// <param name="createMachineDto">创建机器DTO</param>
        /// <returns>创建的机器</returns>
        // [Authorize(Policy = "AdminOnly")] // 临时注释以供前端调试
        [HttpPost]
        public async Task<IActionResult> CreateMachine([FromBody] CreateMachineDTO createMachineDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var machine = await _machineAppService.CreateMachine(createMachineDto);
            if (!machine)
            {
                return BadRequest("创建机器失败");
            }
            return Ok(machine);
        }


        /// <summary>
        /// 更新指定ID的机器
        /// </summary>
        /// <param name="id">机器ID</param>
        /// <param name="updateMachineDto">更新机器DTO</param>
        /// <returns>更新后的机器</returns>
        // [Authorize(Policy = "AdminOnly")] // 临时注释以供前端调试
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMachine(int id,string status)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var machine = await _machineAppService.ReviseMachineStatus(id, status);
            if (machine == false)
            {
                return NotFound($"更新失败");
            }
            return Ok(machine);
        }


        /// <summary>
        /// 删除指定ID的机器
        /// </summary>
        /// <param name="id">机器ID</param>
        /// <returns>无内容</returns>
        // [Authorize(Policy = "AdminOnly")] // 临时注释以供前端调试
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMachine(int id)
        {
            var result = await _machineAppService.DeleteMachine(id);
            if (!result)
            {
                return NotFound($"删除失败");
            }
            return Ok();
        }

        /// <summary>
        /// 获取指定ID的机器详情
        /// </summary>
        /// <param name="id">机器ID</param>
        /// <returns>机器详情DTO</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<MachinesDTO>> GetMachine(int id)
        {
            var machine = await _machineAppService.GetMachine(id);
            if (machine == null)
            {
                return NotFound($"机器ID为{id}的机器不存在");
            }
            return Ok(machine);
        }

        /// <summary>
        /// 获取所有机器
        /// </summary>
        /// <returns>所有机器的集合</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MachinesDTO>>> GetAllMachines()
        {
            var machines = await _machineAppService.GetAllMachines();
            if (machines == null)
            {
                throw new Exception("没有机器");
            }
            return Ok(machines);
        }
    }
}
