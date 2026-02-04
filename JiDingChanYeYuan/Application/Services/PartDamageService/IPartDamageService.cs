using JiDingChanYeYuan.Application.DTOs.PartDamageDTO;
using JiDingChanYeYuan.DoMain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

﻿namespace JiDingChanYeYuan.Application.Services.PartDamageService
{   
    /// <summary>
    /// 部品损坏记录服务接口
    /// </summary>
    public interface IPartDamageService
    {
        /// <summary>
        /// 创建部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录创建DTO</param>
        /// <returns>是否创建成功</returns>
        Task<bool> Create(CreatePartDamageDTO partDamage);
        /// <summary>
        /// 更新部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录更新DTO</param>
        /// <returns>是否更新成功</returns>
        Task<bool> Update(PartDamageDTO partDamage);
        /// <summary>
        /// 删除部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>是否删除成功</returns>
        Task<bool> Delete(int id);
        /// <summary>
        /// 根据ID获取部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>部品损坏记录DTO</returns>
        Task<PartDamageDTO> GetById(int id);
        /// <summary>
        /// 根据员工ID获取部品损坏记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>部品损坏记录DTO的集合</returns>
        Task<IEnumerable<PartDamageDTO>> GetByEmployeeId(int employeeId);
        /// <summary>
        /// 根据机器ID获取部品损坏记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>部品损坏记录DTO的集合</returns>
        Task<IEnumerable<PartDamageDTO>> GetByMachineId(int machineId);
        /// <summary>
        /// 获取所有部品损坏记录
        /// </summary>
        /// <returns>所有部品损坏记录的集合</returns>
        Task<IEnumerable<PartDamageDTO>> GetAll();

        /// <summary>
        /// 获取所有未还原的部品损坏记录
        /// </summary>
        /// <returns>未还原记录集合</returns>
        Task<IEnumerable<PartDamageDTO>> GetUnrestored();

        /// <summary>
        /// 获取所有已还原的部品损坏记录
        /// </summary>
        /// <returns>已还原记录集合</returns>
        Task<IEnumerable<PartDamageDTO>> GetRestored();

        /// <summary>
        /// 还原部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <param name="restoreNotes">还原备注</param>
        /// <returns>是否还原成功</returns>
        Task<bool> RetrunPartDamage(int id, string restoreNotes);
    }
}
