namespace LeadingEndApp.Server.Entity
{
    /// <summary>
    /// 角色-菜单 关联表
    /// </summary>
    public class SysRoleMenu
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
    }
}
