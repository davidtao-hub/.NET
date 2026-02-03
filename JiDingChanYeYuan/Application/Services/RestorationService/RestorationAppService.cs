using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.Application.DTOs.RestorationDTO;

namespace JiDingChanYeYuan.Application.Services.RestorationService
{
    public class RestorationAppService : IRestorationAppService
    {
        /// <summary>
        /// 复原记录应用服务
        /// </summary>
        /// <param name="restorationRepository">复原记录仓储接口</param>
        private readonly IRestorationRepository _restorationRepository;
        private readonly IMachineRepository _machineRepository;
        private readonly IEmployeeRepository _employeeRepository;
        public RestorationAppService(IRestorationRepository restorationRepository, IMachineRepository machineRepository, IEmployeeRepository employeeRepository)
        {
            _restorationRepository = restorationRepository;
            _machineRepository = machineRepository;
            _employeeRepository = employeeRepository;
        }
        /// <summary>
        /// 创建复原记录
        /// </summary>
        /// <param name="dto"></param>  
        /// <returns></returns>
        public async Task<bool> Add(CreateRestoration dto)
        {
            var machines = new List<Machine>();
            foreach (var machineId in dto.MachineId)
            {
                var machine = await _machineRepository.GetByIdAsync(machineId);
                if (machine != null)
                {
                    machines.Add(machine);
                }
            }

            if (machines.Count == 0)
            {
                throw new Exception("关联的机器不能为空或机器不存在");
            }

            Employee? employee = null;
            if (dto.EmployeeId > 0)
            {
                employee = await _employeeRepository.GetById(dto.EmployeeId);
            }

            var restoration = new Restoration(
                machines,
                employee,
                dto.UserName,
                dto.RestorationDate,
                dto.SoftwareSystemRetrun,
                dto.NozzleRetrun,
                dto.NetworkCableRetrun,
                dto.HomeAppliancesRetrun,
                dto.VoltageStabilizerRetrun,
                dto.ToolRetrun,
                dto.DocumentFilling,
                dto.ProblemsFound ?? "无",
                dto.Notes ?? ""
            );
            await _restorationRepository.Add(restoration);
            return await _restorationRepository.SaveChanges();
        }

        /// <summary>
        /// 删除复原记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>     
        public async Task<bool> Delete(int id)
        {
            var restoration = await _restorationRepository.GetById(id);
            if (restoration == null)
            {
                throw new Exception("要删除的复原记录不存在");
            }
            await _restorationRepository.Delete(restoration);
            return await _restorationRepository.SaveChanges();
        }
        /// <summary>
        /// 更新复原记录
        /// </summary>
        /// <param name="restoration"></param>
        /// <returns></returns>
        public async Task<bool> Update(UpdateRestoration dto)
        {
            var restoration = await _restorationRepository.GetById(dto.Id);
            if (restoration == null)
            {
                throw new Exception("要更新的复原记录不存在");
            }
            var machines = new List<Machine>();
            foreach (var machineId in dto.MachineId)
            {
                var machine = await _machineRepository.GetByIdAsync(machineId);
                machines.Add(machine);
            }
            Employee? employee = null;
            if (dto.EmployeeId > 0)
            {
                 employee = await _employeeRepository.GetById(dto.EmployeeId);
            }
            restoration.Update(
                machines,
                employee,
                dto.UserName,
                dto.RestorationDate,
                dto.SoftwareSystemRetrun,
                dto.NozzleRetrun,
                dto.NetworkCableRetrun,
                dto.HomeAppliancesRetrun,
                dto.VoltageStabilizerRetrun,
                dto.ToolRetrun,
                dto.DocumentFilling,
                dto.ProblemsFound,
                dto.Notes
            );
            await _restorationRepository.Update(restoration);
            return await _restorationRepository.SaveChanges();
        }
        /// <summary>
        /// 获取所有复原记录
        /// </summary>
        /// <returns></returns> 
        public async Task<IEnumerable<Restoration>> GetAll()
        {
            return await _restorationRepository.GetAll();
        }


        /// <summary>
        /// 获取复原记录ById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CreateRestoration> GetById(int id)
        {
            var restoration = await _restorationRepository.GetById(id);
            if (restoration == null)
            {
                throw new Exception("要获取的复原记录不存在");
            }
            return new CreateRestoration
            {
                MachineId = restoration.Machines.Select(m => m.Id).ToList(),
                EmployeeId = restoration.Employee?.Id ?? 0,
                UserName = restoration.UserName,
                RestorationDate = restoration.RestorationDate,
                SoftwareSystemRetrun = restoration.SoftwareSystemRetrun,
                NozzleRetrun = restoration.NozzleRetrun,
                NetworkCableRetrun = restoration.NetworkCableRetrun,
                HomeAppliancesRetrun = restoration.HomeAppliancesRetrun,
                VoltageStabilizerRetrun = restoration.VoltageStabilizerRetrun,
                ToolRetrun = restoration.ToolRetrun,
                DocumentFilling = restoration.DocumentFilling,
                ProblemsFound = restoration.ProblemsFound,
                Notes = restoration.Notes
            };
        }

        public async Task<List<DateTime>> GetRestorationDaysOfMonthAsync(int year, int month)
        {
            return await _restorationRepository.GetRestorationDatesByMonthAsync(year, month);
        }

        public async Task<List<Restoration>> GetByDateAsync(DateTime date)
        {
            return await _restorationRepository.GetByDateAsync(date);
        }

    }
}
