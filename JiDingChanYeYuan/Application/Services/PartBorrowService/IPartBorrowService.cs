using JiDingChanYeYuan.Application.DTOs.PartBorrowDTO;
namespace JiDingChanYeYuan.Application.Services.PartBorrowService
{
    /// <summary>
    /// 部品借用记录服务接口
    /// </summary>
    public interface IPartBorrowService
    {
        /// <summary>
        /// 创建部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        Task<bool> Create(CreatePartBorrow partBorrow);

        /// <summary>
        /// 更新部品借用记录
        /// </summary>
        /// <param name="partBorrow">部品借用实体</param>
        /// <returns>异步任务</returns>
        Task<bool> Update(PartBorrowDTO partBorrow);

        /// <summary>
        /// 删除部品借用记录
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <returns>异步任务</returns>
        Task<bool> Delete(int id);


        /// <summary>
        /// 根据ID获取部品借用记录
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <returns>部品借用记录实体</returns>
        Task<PartBorrowDTO> GetById(int id);

        /// <summary>
        /// 根据借用记录员工ID获取部品借用记录列表
        /// </summary>
        /// <param name="employeeId">借用记录员工ID</param>
        /// <returns>部品借用记录列表</returns>
        Task<IEnumerable<PartBorrowDTO>> GetByEmployeeId(int employeeId);

        /// <summary>
        /// 根据借用记录机器ID获取部品借用记录列表
        /// </summary>
        /// <param name="machineId">借用记录机器ID</param>
        /// <returns>部品借用记录列表</returns>
        Task<IEnumerable<PartBorrowDTO>> GetByMachineId(int machineId);

        /// <summary>
        /// 获取所有部品借用记录
        /// </summary>
        /// <returns>部品借用记录列表</returns>
        Task<IEnumerable<PartBorrowDTO>> GetAll();

        /// <summary>
        /// 获取所有未归还的部品借用记录
        /// </summary>
        /// <returns>未归还记录列表</returns>
        Task<IEnumerable<PartBorrowDTO>> GetUnreturned();

        /// <summary>
        /// 获取所有已归还的部品借用记录
        /// </summary>
        /// <returns>已归还记录列表</returns>
        Task<IEnumerable<PartBorrowDTO>> GetReturned();

        /// <summary>
        /// 归还部品
        /// </summary>
        /// <param name="id">部品借用记录ID</param>
        /// <param name="ReturnNotes">归还备注</param>
        /// <returns>异步任务</returns>
        Task<bool> ReturnPart(int id,string ReturnNotes);
    }
}
