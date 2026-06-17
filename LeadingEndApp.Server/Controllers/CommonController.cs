using LeadingEndApp.Server.Dto.Input;
using LeadingEndApp.Server.Filters;
using LeadingEndApp.Server.Helper;
using LeadingEndApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace LeadingEndApp.Server.Controllers
{
    /// <summary>
    /// 通用CRUD接口，前端通用模板统一调用
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class CommonController : BaseController
    {
        private readonly SqlProcHelper _sqlHelper;

        public CommonController(SqlProcHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        /// <summary>
        /// 通用查询
        /// </summary>
        [HttpPost("list")]
        [Permission("common:list")]
        public IActionResult CommonList([FromBody] OperateProcDto dto)
        {
            var parameters = BuildSqlParams(dto.Params);
            var dt = _sqlHelper.ExecuteQuery(dto.ProcName, parameters);
            return Ok(ResultModel<DataTable>.Success(dt));
        }

        /// <summary>
        /// 通用增删改操作
        /// </summary>
        [HttpPost("operate")]
        [Permission("common:operate")]
        public IActionResult CommonOperate([FromBody] OperateProcDto dto)
        {
            var parameters = BuildSqlParams(dto.Params);
            var rows = _sqlHelper.ExecuteNonQuery(dto.ProcName, parameters);
            return rows > 0
                ? Ok(ResultModel<int>.Success(rows, "操作成功"))
                : Ok(ResultModel<int>.Fail("操作失败"));
        }

        #region 解析JSON参数为SqlParameter
        private SqlParameter[]? BuildSqlParams(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            if (dict == null || !dict.Any()) return null;

            var list = new List<SqlParameter>();
            foreach (var kv in dict)
            {
                list.Add(new SqlParameter($"@{kv.Key}", kv.Value ?? DBNull.Value));
            }
            return list.ToArray();
        }
        #endregion
    }
}
