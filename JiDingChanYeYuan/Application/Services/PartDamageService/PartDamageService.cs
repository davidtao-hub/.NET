using JiDingChanYeYuan.Application.DTOs.PartDamageDTO;
using JiDingChanYeYuan.DoMain.Entities;
using JiDingChanYeYuan.DoMain.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JiDingChanYeYuan.Application.Services.PartDamageService
{
    public class PartDamageService : IPartDamageService
    {
        private readonly IPartDamageRepository _partDamageRepository;
        private readonly IMachineRepository _machineRepository;

        public PartDamageService(IPartDamageRepository partDamageRepository, IMachineRepository machineRepository)
        {
            _partDamageRepository = partDamageRepository;
            _machineRepository = machineRepository;
        }
        /// <summary>
        /// 创建部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录创建DTO</param>
        /// <returns>是否创建成功</returns>
        public async Task<bool> Create(CreatePartDamageDTO partDamage)
        {
            var machine = await _machineRepository.GetByIdAsync(partDamage.MachineId);
            if (machine == null)
            {
                throw new System.Exception("Machine not found");
            }

            var partDamageEntity = new PartDamage(
                partDamage.EmployeeId,
                partDamage.MachineId,
                partDamage.PartName,
                partDamage.PartNumber,
                partDamage.DamageDescription,
                partDamage.Reporter
            );

            await _partDamageRepository.Create(partDamageEntity);
            return await _partDamageRepository.SaveChangesAsync();
        }
        /// <summary>
        /// 删除部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> Delete(int id)
        {
            var partDamageEntity = await _partDamageRepository.GetById(id);
            if (partDamageEntity == null)
            {
                throw new System.Exception("Part damage record not found");
            }

            await _partDamageRepository.Delete(partDamageEntity);
            return await _partDamageRepository.SaveChangesAsync();
        }
        /// <summary>
        /// 获取所有部品损坏记录
        /// </summary>
        /// <returns>所有部品损坏记录的集合</returns>
        public async Task<IEnumerable<PartDamageDTO>> GetAll()
        {
            var partDamageEntities = await _partDamageRepository.GetAll();
            return partDamageEntities.Select(pd => new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            });
        }
        /// <summary>
        /// 获取所有未还原的部品损坏记录
        /// </summary>
        /// <returns>未还原记录集合</returns>
        public async Task<IEnumerable<PartDamageDTO>> GetUnrestored()
        {
            var partDamageEntities = await _partDamageRepository.GetUnrestored();
            return partDamageEntities.Select(pd => new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            });
        }
        /// <summary>
        /// 获取所有已还原的部品损坏记录
        /// </summary>
        /// <returns>已还原记录集合</returns>
        public async Task<IEnumerable<PartDamageDTO>> GetRestored()
        {
            var partDamageEntities = await _partDamageRepository.GetRestored();
            return partDamageEntities.Select(pd => new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            });
        }
        /// <summary>
        /// 根据员工ID获取部品损坏记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>指定员工ID的部品损坏记录的集合</returns>
        public async Task<IEnumerable<PartDamageDTO>> GetByEmployeeId(int employeeId)
        {
            var partDamageEntities = await _partDamageRepository.GetByEmployeeId(employeeId);
            return partDamageEntities.Select(pd => new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            });
        }
        /// <summary>
        /// 根据部品损坏记录ID获取部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <returns>指定部品损坏记录ID的部品损坏记录实体</returns>
        public async Task<PartDamageDTO> GetById(int id)
        {
            var pd = await _partDamageRepository.GetById(id);
            if (pd == null) return null;

            return new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            };
        }
        /// <summary>
        /// 获取指定机器的所有部品损坏记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>部品损坏记录DTO列表</returns>
        public async Task<IEnumerable<PartDamageDTO>> GetByMachineId(int machineId)
        {
            var partDamageEntities = await _partDamageRepository.GetByMachineId(machineId);
            return partDamageEntities.Select(pd => new PartDamageDTO
            {
                Id = pd.Id,
                EmployeeId = pd.EmployeeId,
                MachineId = pd.MachineId,
                MachineName = pd.Machine?.Name,
                PartName = pd.PartName,
                PartNumber = pd.PartNumber,
                DamageDescription = pd.DamageDescription,
                DamageDate = pd.ReportDate,
                Reporter = pd.Reporter,
                IsRestored = pd.IsRestored,
                RestoredDate = pd.RestoredDate,
                RestoreNotes = pd.RestoreNotes
            });
        }

        /// <summary>
        /// 更新部品损坏记录
        /// </summary>
        /// <param name="partDamage">部品损坏记录DTO</param>
        /// <returns>是否更新成功</returns>
        public async Task<bool> Update(PartDamageDTO partDamage)
        {
            var partDamageEntity = await _partDamageRepository.GetById(partDamage.Id);
            if (partDamageEntity == null)
            {
                throw new System.Exception("Part damage record not found");
            }

            var machine = await _machineRepository.GetByIdAsync(partDamage.MachineId);
            if (machine == null)
            {
                throw new System.Exception("Machine not found");
            }

            partDamageEntity.UpdatePartDamage(
                partDamage.EmployeeId,
                partDamage.MachineId,
                partDamage.PartName,
                partDamage.PartNumber,
                partDamage.DamageDescription,
                partDamage.DamageDate,
                partDamage.Reporter
            );

            await _partDamageRepository.Update(partDamageEntity);
            return await _partDamageRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 还原部品损坏记录
        /// </summary>
        /// <param name="id">部品损坏记录ID</param>
        /// <param name="restoreNotes">还原备注</param>
        /// <returns>是否还原成功</returns>
        public async Task<bool> RetrunPartDamage(int id, string restoreNotes)
        {
            var partDamageEntity = await _partDamageRepository.GetById(id);
            if (partDamageEntity == null)
            {
                throw new System.Exception("Part damage record not found");
            }

            partDamageEntity.RetrunPartDamage(restoreNotes);
            await _partDamageRepository.Update(partDamageEntity);
            return await _partDamageRepository.SaveChangesAsync();
        }
    }
}
