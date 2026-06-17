namespace LeadingEndApp.Server.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// 字符串空判断
        /// </summary>
        public static bool IsNullOrEmpty(this string? str)
        {
            return string.IsNullOrEmpty(str);
        }
    }
}
