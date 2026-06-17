using static LeadingEndApp.Server.Global.Enum.CommonEnum;

namespace LeadingEndApp.Server.Entity
{
    /// <summary>
    /// 系统菜单（动态路由）
    /// </summary>
    public class SysMenu
    {
        public int Id { get; set; }
        public string MenuName { get; set; } = string.Empty;
        /// <summary>
        /// 前端路由地址
        /// </summary>
        public string Path { get; set; } = string.Empty;
        /// <summary>
        /// 前端组件路径，为空则使用通用模板
        /// </summary>
        public string Component { get; set; } = string.Empty;
        /// <summary>
        /// Element Plus 图标名
        /// </summary>
        public string Icon { get; set; } = string.Empty;
        /// <summary>
        /// 父菜单ID
        /// </summary>
        public int ParentId { get; set; }
        /// <summary>
        /// 排序号
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 权限标识
        /// </summary>
        public string Perms { get; set; } = string.Empty;
        public DataStatus IsDeleted { get; set; }
    }
}
