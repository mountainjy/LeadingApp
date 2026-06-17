using System.Security.Cryptography;
using System.Text;

namespace LeadingEndApp.Server.Helper
{
    /// <summary>
    /// 密码工具类
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// MD5加密
        /// </summary>
        public static string Md5Encrypt(string pwd)
        {
            if (string.IsNullOrEmpty(pwd)) return string.Empty;
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(pwd));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
