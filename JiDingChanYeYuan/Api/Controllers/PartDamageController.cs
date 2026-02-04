using Microsoft.AspNetCore.Mvc;
using JiDingChanYeYuan.Application.Services.PartDamageService;
using JiDingChanYeYuan.Application.DTOs.PartDamageDTO;

namespace JiDingChanYeYuan.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PartDamageController : ControllerBase
    {
        private readonly IPartDamageService _partDamageService;

        public PartDamageController(IPartDamageService partDamageService)
        {
            _partDamageService = partDamageService;
        }

        /// <summary>
        /// 还原部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <param name="restoreNotes">还原备注</param>
        /// <returns>是否还原成功</returns>
        [HttpPost]
        public async Task<IActionResult> RestorePartDamage(int id, string restoreNotes)
        {
            var result = await _partDamageService.RetrunPartDamage(id, restoreNotes);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 创建部品损坏记录
        /// </summary>
        /// <param name="createPartDamage">部品损坏记录创建DTO</param>
        /// <returns>是否创建成功</returns>
        [HttpPost]
        public async Task<IActionResult> CreatePartDamage(CreatePartDamageDTO createPartDamage)
        {
            var result = await _partDamageService.Create(createPartDamage);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 删除部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>是否删除成功</returns>
        [HttpDelete]
        public async Task<IActionResult> DeletePartDamage(int id)
        {
            var result = await _partDamageService.Delete(id);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 获取所有部品损坏记录
        /// </summary>
        /// <returns>所有部品损坏记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllPartDamage()
        {
            var result = await _partDamageService.GetAll();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 获取未还原的部品损坏记录
        /// </summary>
        /// <returns>未还原记录集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetUnrestoredPartDamage()
        {
            var result = await _partDamageService.GetUnrestored();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 获取已还原的部品损坏记录
        /// </summary>
        /// <returns>已还原记录集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetRestoredPartDamage()
        {
            var result = await _partDamageService.GetRestored();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据员工ID获取部品损坏记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>指定员工ID的部品损坏记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var result = await _partDamageService.GetByEmployeeId(employeeId);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据部品损坏记录ID获取部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>指定部品损坏记录ID的部品损坏记录实体</returns>
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _partDamageService.GetById(id);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据机器ID获取部品损坏记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>指定机器ID的部品损坏记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetByMachineId(int machineId)
        {
            var result = await _partDamageService.GetByMachineId(machineId);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 更新部品损坏记录
        /// </summary>
        /// <param name="updatePartDamage">部品损坏记录更新DTO</param>
        /// <returns>是否更新成功</returns>
        [HttpPut]
        public async Task<IActionResult> UpdatePartDamage(PartDamageDTO updatePartDamage)
        {
            var result = await _partDamageService.Update(updatePartDamage);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }
    }
}
