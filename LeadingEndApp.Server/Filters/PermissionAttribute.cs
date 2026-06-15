namespace LeadingEndApp.Server.Filters
{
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
