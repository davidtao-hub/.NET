namespace JiDingChanYeYuan.Application.DTOs.PermissionDTO
{
    /// <summary>
    /// 创建权限数据传输对象
    /// </summary>
    public class CreatePermission
    {
        /// <summary>
        /// 员工角色（管理员、普通用户）
        /// </summary>
        public string Role { get; set; }
        /// <summary>
        /// 账号状态（启用、停用）
        /// </summary>
        public string Status { get; set; } = "启用";

        /// <summary>
        /// 员工主键
        /// </summary>
        public int EmployeeId { get; set; }
    }
}
