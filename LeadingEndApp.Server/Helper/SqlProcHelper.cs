using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LeadingEndApp.Server.Helper
{
    /// <summary>
    /// SQL Server 存储过程通用帮助类
    /// </summary>
    public class SqlProcHelper
    {
        private readonly string _connStr;

        public SqlProcHelper(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("DefaultConnection")!;
        }

        /// <summary>
        /// 执行查询存储过程 返回DataTable
        /// </summary>
        public DataTable ExecuteQuery(string procName, SqlParameter[]? parameters = null)
        {
            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(procName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }

        /// <summary>
        /// 执行增删改存储过程 返回受影响行数
        /// </summary>
        public int ExecuteNonQuery(string procName, SqlParameter[]? parameters = null)
        {
            using var conn = new SqlConnection(_connStr);
            using var cmd = new SqlCommand(procName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}