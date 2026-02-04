using JiDingChanYeYuan.Application.DTOs.MachineDTO;
using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;

namespace JiDingChanYeYuan.Application.Services.MachineService
{
    /// <summary>
    /// 机器应用服务
    /// 实现IMachineAppService接口，提供机器相关的应用服务
    /// </summary>
    public class MachineAppService : IMachineAppService
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="machineRepository">机器仓储，用于数据访问</param>
        private readonly IMachineRepository _machineRepository;

        public MachineAppService(IMachineRepository machineRepository)
        {
            _machineRepository = machineRepository;
        }

        /// <summary>
        /// 创建新机器
        /// </summary>
        /// <param name="createMachineDTO">创建机器DTO，包含机器名称</param>
        /// <returns>异步任务，返回创建结果（成功/失败）</returns>
        public async Task<bool> CreateMachine(CreateMachineDTO createMachineDTO)
        {
            var machine = new Machine(createMachineDTO.Name);
            if (!string.IsNullOrEmpty(createMachineDTO.Status))
            {
                machine.ReviseMachineStatus(createMachineDTO.Status);
            }
            
            await _machineRepository.AddAsync(machine);
            return await _machineRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 更新机器状态
        /// </summary>
        /// <param name="status">新的机器状态</param>
        /// <returns>异步任务，返回更新结果（成功/失败）</returns>
        public async Task<bool> ReviseMachineStatus(int MachineId, string status)
        {
            var machine = await _machineRepository.GetByIdAsync(MachineId);
            if (machine == null)
            {
                throw new Exception($"要更新的机器不存在");
            }
            machine.ReviseMachineStatus(status);
            return await _machineRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 删除机器
        /// </summary>
        /// <param name="MachineId">机器ID</param>
        /// <returns>异步任务，返回删除结果（成功/失败）</returns>
        public async Task<bool> DeleteMachine(int MachineId)
        {
            var machine = await _machineRepository.GetByIdAsync(MachineId);
            if (machine == null)
            {
                throw new Exception($"机器ID为{MachineId}的机器不存在");
            }
            await _machineRepository.DeleteAsync(machine.Id);
            return await _machineRepository.SaveChangesAsync();
        }


        /// <summary>
        /// 获取机器详情
        /// </summary>
        /// <param name="MachineId">机器ID</param>
        /// <returns>异步任务，返回机器详情DTO</returns>
        public async Task<MachinesDTO> GetMachine(int MachineId)
        {
            var machine = await _machineRepository.GetByIdAsync(MachineId);
            if (machine == null)
            {
                throw new Exception($"机器ID为{MachineId}的机器不存在");
            }
            return new MachinesDTO
            {
                Id = machine.Id,
                Name = machine.Name,
                Status = machine.Status,
                Reservations = machine.Reservations,
                Restorations = machine.Restorations,
                PartDamages = machine.PartDamages,
                PartBorrows = machine.PartBorrows
            };
        }

        /// <summary>
        /// 获取所有机器
        /// </summary>
        /// <returns>所有机器的集合</returns>
        public async Task<IEnumerable<MachinesDTO>> GetAllMachines()
        {
            var machines = await _machineRepository.GetAllAsync();
            return machines.Select(machine => new MachinesDTO
            {
                Id = machine.Id,
                Name = machine.Name,
                Status = machine.Status,
                // 列表视图不需要加载复杂的关联记录，避免序列化循环引用
                Reservations = null,
                Restorations = null,
                PartDamages = null,
                PartBorrows = null
            });
        }
    }
}
