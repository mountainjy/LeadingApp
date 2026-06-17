namespace LeadingEndApp.Server.Entity
{
    /// <summary>
    /// 角色权限细粒度表（扩展用）
    /// </summary>
    public class SysRolePerm
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string PermCode { get; set; } = string.Empty;
    }
}
