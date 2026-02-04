using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JiDingChanYeYuan.Application.Services.PartBorrowService;
using JiDingChanYeYuan.Application.DTOs.PartBorrowDTO;
namespace JiDingChanYeYuan.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class PartBorrowController : ControllerBase
    {
        private readonly IPartBorrowService _partBorrowService;
        public PartBorrowController(IPartBorrowService partBorrowService)
        {
            _partBorrowService = partBorrowService;
        }

        /// <summary>
        /// 归还部品
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <param name="ReturnNotes">归还备注</param>
        /// <returns>是否归还成功</returns>
        [HttpPost]
        public async Task<IActionResult> ReturnPart(int id,string ReturnNotes)
        {
            var result = await _partBorrowService.ReturnPart(id,ReturnNotes);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 创建部品拆借记录
        /// </summary>
        /// <param name="createPartBorrow">部品拆借记录创建DTO</param>
        /// <returns>是否创建成功</returns>
        [HttpPost]
        public async Task<IActionResult> CreatePartBorrow(CreatePartBorrow createPartBorrow)
        {
            var result = await _partBorrowService.Create(createPartBorrow);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 删除部品拆借记录
        /// </summary>
        /// <param name="id">部品拆借记录ID</param>
        /// <returns>是否删除成功</returns>
        [HttpDelete]
        public async Task<IActionResult> DeletePartBorrow(int id)
        {
            var result = await _partBorrowService.Delete(id);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }
        /// <summary>
        /// 获取所有部品拆借记录
        /// </summary>
        /// <returns>所有部品拆借记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllPartBorrow()
        {
            var result = await _partBorrowService.GetAll();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 获取所有未归还的部品借用记录
        /// </summary>
        /// <returns>未归还记录集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetUnreturnedPartBorrow()
        {
            var result = await _partBorrowService.GetUnreturned();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 获取所有已归还的部品借用记录
        /// </summary>
        /// <returns>已归还记录集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetReturnedPartBorrow()
        {
            var result = await _partBorrowService.GetReturned();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据员工ID获取部品拆借记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>指定员工ID的部品拆借记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var result = await _partBorrowService.GetByEmployeeId(employeeId);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据部品拆借记录ID获取部品拆借记录
        /// </summary>
        /// <param name="id">部品拆借记录ID</param>
        /// <returns>指定部品拆借记录ID的部品拆借记录实体</returns>
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _partBorrowService.GetById(id);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据机器ID获取部品拆借记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>指定机器ID的部品拆借记录的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetByMachineId(int machineId)
        {
            var result = await _partBorrowService.GetByMachineId(machineId);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 更新部品拆借记录
        /// </summary>
        /// <param name="id">部品拆借记录ID</param>
        /// <param name="updatePartBorrow">部品拆借记录更新DTO</param>
        /// <returns>是否更新成功</returns>
        [HttpPut]
        public async Task<IActionResult> UpdatePartBorrow(PartBorrowDTO updatePartBorrow)
        {
            var result = await _partBorrowService.Update(updatePartBorrow);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }
    }
}
