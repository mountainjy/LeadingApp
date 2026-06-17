using static LeadingEndApp.Server.Global.Enum.CommonEnum;

namespace LeadingEndApp.Server.Entity
{
    /// <summary>
    /// 系统角色
    /// </summary>
    public class SysRole
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleDesc { get; set; } = string.Empty;
        /// <summary>
        /// 权限标识集合 逗号分隔
        /// </summary>
        public string Perms { get; set; } = string.Empty;
        public DataStatus IsDeleted { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
