using static LeadingEndApp.Server.Global.Enum.CommonEnum;

namespace LeadingEndApp.Server.Entity
{
    /// <summary>
    /// 系统用户
    /// </summary>
    public class SysUser
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NickName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public DataStatus IsDeleted { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
