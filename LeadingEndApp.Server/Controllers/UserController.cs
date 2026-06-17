using LeadingEndApp.Server.Dto.Input;
using LeadingEndApp.Server.Dto.Output;
using LeadingEndApp.Server.Entity;
using LeadingEndApp.Server.Extensions;
using LeadingEndApp.Server.Filters;
using LeadingEndApp.Server.Helper;
using LeadingEndApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LeadingEndApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : BaseController
    {
        private readonly SqlProcHelper _sqlHelper;
        private readonly JwtHelper _jwtHelper;

        public UserController(SqlProcHelper sqlHelper, JwtHelper jwtHelper)
        {
            _sqlHelper = sqlHelper;
            _jwtHelper = jwtHelper;
        }

        /// <summary>
        /// 登录
        /// </summary>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var param = new[]
            {
                new SqlParameter("@UserName", dto.UserName),
                new SqlParameter("@Password", PasswordHelper.Md5Encrypt(dto.Password))
            };
            var dt = _sqlHelper.ExecuteQuery("Proc_User_Login", param);
            if (dt.Rows.Count == 0)
                return Ok(ResultModel<LoginResultDto>.Fail("用户名或密码错误"));

            var user = dt.ToList<SysUser>().First();
            // 查询角色权限
            var roleParam = new[] { new SqlParameter("@RoleId", user.RoleId) };
            var roleDt = _sqlHelper.ExecuteQuery("Proc_Role_GetPerms", roleParam);
            var perms = roleDt.Rows.Count > 0 ? roleDt.Rows[0]["Perms"].ToString() : "";

            // 生成Token
            var token = _jwtHelper.GenerateToken(user.Id, user.UserName, perms);
            var result = new LoginResultDto
            {
                Token = token,
                UserId = user.Id,
                UserName = user.UserName,
                RoleId = user.RoleId
            };
            return Ok(ResultModel<LoginResultDto>.Success(result, "登录成功"));
        }

        [HttpGet("list")]
        [Permission("user:list")]
        public IActionResult UserList()
        {
            var dt = _sqlHelper.ExecuteQuery("Proc_User_GetList");
            return Ok(ResultModel<List<SysUser>>.Success(dt.ToList<SysUser>()));
        }
    }
}
