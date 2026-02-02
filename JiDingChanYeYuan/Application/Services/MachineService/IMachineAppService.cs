using JiDingChanYeYuan.Application.DTOs.MachineDTO;

namespace JiDingChanYeYuan.Application.Services.MachineService
{
    /// <summary>
    /// 机器应用服务接口
    /// 定义了机器相关的应用服务操作
    /// </summary>
    public interface IMachineAppService
    {
        /// <summary>
        /// 创建新机器
        /// </summary>
        /// <param name="createMachineDTO">创建机器DTO，包含机器名称等信息</param>
        /// <returns>异步任务，返回创建结果（成功/失败）</returns>
        Task<bool> CreateMachine(CreateMachineDTO createMachineDTO);

        /// <summary>
        /// 更新机器状态
        /// </summary>
        /// <param name="MachineId">机器ID</param>
        /// <param name="status">新的机器状态</param>
        /// <returns>异步任务，返回更新结果（成功/失败）</returns>
        Task<bool> ReviseMachineStatus(int MachineId, string status);

        /// <summary>
        /// 删除机器
        /// </summary>
        /// <param name="MachineId">机器ID</param>
        /// <returns>异步任务，返回删除结果（成功/失败）</returns>
        Task<bool> DeleteMachine(int MachineId);

        /// <summary>
        /// 获取机器详情
        /// </summary>
        /// <param name="MachineId">机器ID</param>
        /// <returns>异步任务，返回机器详情DTO</returns>
        Task<MachinesDTO> GetMachine(int MachineId);

        /// <summary>
        /// 获取所有机器
        /// </summary>
        /// <returns>所有机器的集合</returns>
        Task<IEnumerable<MachinesDTO>> GetAllMachines();

    }
}
