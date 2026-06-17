namespace LeadingEndApp.Server.Filters
{
    /// <summary>
    /// 接口权限标记
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class PermissionAttribute : Attribute
    {
        public string PermCode { get; }

        public PermissionAttribute(string permCode)
        {
            PermCode = permCode;
        }
    }
}
