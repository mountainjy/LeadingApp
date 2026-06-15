using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LeadingEndApp.Server.Helper
{
    public class SqlProcHelper
    {
        private readonly string _connStr;
        public SqlProcHelper(IConfiguration config)
        {
            _connStr = config.GetConnectionString("DefaultConnection")!;
        }

        /// <summary>
        /// 执行查询类存储过程，返回DataTable
        /// </summary>
        public DataTable ExecQuery(string procName, SqlParameter[]? parameters = null)
        {
            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(procName, conn) { CommandType = CommandType.StoredProcedure };
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        /// <summary>
        /// 执行增删改存储过程，返回受影响行数
        /// </summary>
        public int ExecNonQuery(string procName, SqlParameter[]? parameters = null)
        {
            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(procName, conn) { CommandType = CommandType.StoredProcedure };
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}