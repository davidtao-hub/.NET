namespace JiDingChanYeYuan.DoMain.Entities
{   
    // 此信息需要单独建表
    // 该类与员工表为一对一关系
    public class Permission
    {

        /// <summary>
        /// 主键ID
        /// </summary>
        public int Id { get; set; } 
        /// <summary>
        /// 员工角色（管理员、普通用户）
        /// </summary>
        public string Role { get; set; }
        /// <summary>
        /// 账号状态（启用、停用）
        /// </summary>
        public string Status { get; set; } = "启用";


        // 导航属性
        /// <summary>
        /// 员工
        /// </summary>
        public Employee Employee { get; set; }

        /// <summary>
        /// 员工主键
        /// </summary>
        public int EmployeeId {  get; set; }


        #region 内部规范数据

        /// <summary>
        /// 权限管理
        /// </summary>
        /// <param name="role"></param>
        /// <exception cref="Exception"></exception>
        public Permission(int employeeId,string role)
        {
            EmployeeId = employeeId;
            switch (role)
            {
                case "管理员":
                case "员工":
                    Role = role;
                    break;
                default:
                    throw new Exception("请规范管理员人员的信息填写");
            }
        }

        /// <summary>
        /// 修改人员权限
        /// </summary>
        /// <param name="role"></param>
        /// <param name="Status"></param>
        /// <exception cref="Exception"></exception>
        public void RevisePermission(string role, string Status = "启用")
        {
            switch (role)
            {
                case "管理员":
                case "员工":
                    this.Role = role;
                    break;
                default:
                    throw new Exception("请规范管理员人员的信息填写");
            }

            switch (Status)
            {
                case "启用":
                case "停用":
                    this.Status = Status;
                    break;
                default:
                    throw new Exception("请规范管理员人员的信息填写");
            }
        }
        #endregion
    }
}
