using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JiDingChanYeYuan.Application.DTOs.PermissionDTO;  
using JiDingChanYeYuan.Application.Services.PermissionService;

namespace JiDingChanYeYuan.Api.Controllers
{
    /// <summary>
    /// 权限服务控制器
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class PermissionServiceController : ControllerBase
    {
        
        /// <summary>
        /// 权限服务
        /// </summary>
        private readonly IPermissionService _permissionService;
        public PermissionServiceController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permission">要添加的权限实体</param>
        [HttpPut]
        public async Task<IActionResult> Add(CreatePermission permission)
        {
            var result = await _permissionService.Add(permission);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="id">要删除的权限的主键ID</param>
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _permissionService.Delete(id);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }


        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="permission">要更新的权限实体</param>
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePermission permission)
        {
            var result = await _permissionService.Update(permission);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }


        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>所有权限的集合</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _permissionService.GetAll();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        /// <summary>
        /// 根据主键ID获取权限
        /// </summary>
        /// <param name="id">要获取的权限的主键ID</param>
        /// <returns>指定主键ID的权限实体</returns>
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _permissionService.GetById(id);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

    }
}
