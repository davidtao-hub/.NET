using JiDingChanYeYuan.Application.DTOs.PartBorrowDTO;
using JiDingChanYeYuan.DoMain.Interface;
using JiDingChanYeYuan.DoMain.Entities;
namespace JiDingChanYeYuan.Application.Services.PartBorrowService
{
    /// <summary>
    /// 部品拆借记录服务实现类
    /// </summary>
    public class PartBorrowService : IPartBorrowService
    {
        private readonly IPartBorrowRepository _partBorrowRepository;
        private readonly IMachineRepository _machineRepository;
        public PartBorrowService(IPartBorrowRepository partBorrowRepository,IMachineRepository machineRepository)
        {
            _partBorrowRepository = partBorrowRepository;
            _machineRepository = machineRepository;
        }
        
        /// <summary>
        /// 创建部品拆借记录
        /// </summary>
        /// <param name="partBorrow">部品拆借记录创建DTO</param>
        /// <returns>是否创建成功</returns>
        public async Task<bool> Create(CreatePartBorrow partBorrow)
        {
            var partBorrowEntity = new PartBorrow(
                
                     partBorrow.EmployeeId,
                    partBorrow.MachineId,
                    partBorrow.PartName,
                    partBorrow.PartNumber,
                    partBorrow.Reason,
                    partBorrow.Borrower,
                    partBorrow.ExpectedReturnDate
               );
             await _partBorrowRepository.Create(partBorrowEntity);
             return await _partBorrowRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 删除部品拆借记录
        /// </summary>
        /// <param name="id">部品拆借记录ID</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> Delete(int id)
        {
            var partBorrowEntity = await _partBorrowRepository.GetById(id);
             if(partBorrowEntity == null)
             {
                throw new Exception("部品拆借记录不存在");
             }
             await _partBorrowRepository.Delete(partBorrowEntity);  
             return await _partBorrowRepository.SaveChangesAsync();
        }

        /// <summary>
        /// 获取所有部品拆借记录
        /// </summary>
        /// <returns>部品拆借记录DTO列表</returns>
        public async Task<IEnumerable<PartBorrowDTO>> GetAll()
        {
            var partBorrowEntities = await _partBorrowRepository.GetAll();
           return partBorrowEntities.Select(partBorrow => new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            });
        }

        /// <summary>
        /// 获取所有未归还的部品拆借记录
        /// </summary>
        /// <returns>未归还记录列表</returns>
        public async Task<IEnumerable<PartBorrowDTO>> GetUnreturned()
        {
            var partBorrowEntities = await _partBorrowRepository.GetUnreturned();
            return partBorrowEntities.Select(partBorrow => new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            });
        }

        /// <summary>
        /// 获取所有已归还的部品拆借记录
        /// </summary>
        /// <returns>已归还记录列表</returns>
        public async Task<IEnumerable<PartBorrowDTO>> GetReturned()
        {
            var partBorrowEntities = await _partBorrowRepository.GetReturned();
            return partBorrowEntities.Select(partBorrow => new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            });
        }

        /// <summary>
        /// 根据员工ID获取部品拆借记录
        /// </summary>
        /// <param name="employeeId">员工ID</param>
        /// <returns>部品拆借记录DTO列表</returns>
        public async Task<IEnumerable<PartBorrowDTO>> GetByEmployeeId(int employeeId)
        {
            var partBorrowEntities = await _partBorrowRepository.GetByEmployeeId(employeeId);
            return partBorrowEntities.Select(partBorrow => new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            }); 
        }

        /// <summary>
        /// 根据ID获取部品拆借记录
        /// </summary>
        /// <param name="id">部品拆借记录ID</param>
        /// <returns>部品拆借记录DTO</returns>
        public async Task<PartBorrowDTO> GetById(int id)
        {
            var partBorrow = await _partBorrowRepository.GetById(id);
            return new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            };
        }

        /// <summary>
        /// 根据机器ID获取部品拆借记录
        /// </summary>
        /// <param name="machineId">机器ID</param>
        /// <returns>部品拆借记录DTO列表</returns>
        public async Task<IEnumerable<PartBorrowDTO>> GetByMachineId(int machineId)
        {
            var partBorrow = await _partBorrowRepository.GetByMachineId(machineId);
            return partBorrow.Select(partBorrow => new PartBorrowDTO
            {
                Id = partBorrow.Id,
                EmployeeId = partBorrow.EmployeeId,
                MachineId = partBorrow.MachineId,
                MachineName = partBorrow.Machine?.Name,
                PartName = partBorrow.PartName,
                PartNumber = partBorrow.PartNumber,
                Reason = partBorrow.Reason,
                Borrower = partBorrow.Borrower,
                ExpectedReturnDate = partBorrow.ExpectedReturnDate,
                ActualReturnDate = partBorrow.ActualReturnDate,
                IsReturned = partBorrow.IsReturned,
                ReturnNotes = partBorrow.ReturnNotes
            }); 
        }

        /// <summary>
        /// 更新部品拆借记录
        /// </summary>
        /// <param name="partBorrow">部品拆借记录更新DTO</param>
        /// <returns>是否更新成功</returns>
        public async Task<bool> Update(PartBorrowDTO partBorrow)
        {
                var partBorrowEntity = await _partBorrowRepository.GetById(partBorrow.Id);
                var machineEntity = await _machineRepository.GetByIdAsync(partBorrow.MachineId);
                if (machineEntity == null)
                {
                    throw new Exception("机器不存在");
                }
                if (partBorrowEntity == null)
                {
                    throw new Exception("部品拆借记录不存在");
                }
                partBorrowEntity.UpdatePartBorrow(
                    partBorrow.EmployeeId,
                    partBorrow.MachineId,
                    partBorrow.PartName,
                    partBorrow.PartNumber,
                    partBorrow.Reason,
                    partBorrow.Borrower,
                    partBorrow.ExpectedReturnDate);
             await _partBorrowRepository.Update(partBorrowEntity);
             return await _partBorrowRepository.SaveChangesAsync();
        }


        /// <summary>
        /// 归还部品
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <param name="ReturnNotes">归还备注</param>
        /// <returns>是否归还成功</returns>
        public async Task<bool> ReturnPart(int id,string ReturnNotes)
        {
            var partBorrowEntity = await _partBorrowRepository.GetById(id);
            if (partBorrowEntity == null)
            {
                throw new Exception("部品拆借记录不存在");
            }
            partBorrowEntity.RetrunPartBorrow(ReturnNotes);
            await _partBorrowRepository.Update(partBorrowEntity);
            return await _partBorrowRepository.SaveChangesAsync();
        }
    }
}
