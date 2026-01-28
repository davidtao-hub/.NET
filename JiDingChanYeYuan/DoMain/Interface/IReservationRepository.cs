using JiDingChanYeYuan.DoMain.Entities;

﻿namespace JiDingChanYeYuan.DoMain.Interface
{
    /// <summary>
    /// 预约记录仓储接口
    /// </summary>
    public interface IReservationRepository
    {
        /// <summary>
        /// 获取所有预约记录
        /// </summary>
        /// <returns>异步任务，返回预约记录列表</returns>
        Task<IEnumerable<Reservation>> GetAllAsync();

        /// <summary>
        /// 根据ID获取预约记录
        /// </summary>
        /// <param name="id">预约记录ID</param>
        /// <returns>异步任务，返回预约记录</returns>
        Task<Reservation> GetByIdAsync(int id);

        /// <summary>
        /// 添加预约记录
        /// </summary>
        /// <param name="reservation">要添加的预约记录</param>
        /// <returns>异步任务，返回添加结果（成功/失败）</returns>
        Task AddAsync(Reservation reservation);

        /// <summary>
        /// 更新预约记录
        /// </summary>
        /// <param name="reservation">要更新的预约记录</param>
        /// <returns>异步任务，返回更新结果（成功/失败）</returns>
        Task UpdateAsync(Reservation reservation);

        /// <summary>
        /// 删除预约记录
        /// </summary>
        /// <param name="id">要删除的预约记录ID</param>
        /// <returns>异步任务，返回删除结果（成功/失败）</returns>
        Task DeleteAsync(int id);

        /// <summary>
        /// 异步保存所有更改
        /// </summary>
        /// <returns>一个任务，完成时表示所有更改已保存</returns>
        Task<bool> SaveChangesAsync();
    }
}
