using System.Data;
using System.Text.Json;

namespace LeadingEndApp.Server.Extensions
{
    public static class DataTableExtensions
    {
        /// <summary>
        /// DataTable 转 List<T>
        /// </summary>
        public static List<T> ToList<T>(this DataTable dt) where T : class, new()
        {
            var list = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                var t = new T();
                foreach (DataColumn col in dt.Columns)
                {
                    var prop = t.GetType().GetProperty(col.ColumnName);
                    if (prop != null && row[col] != DBNull.Value)
                    {
                        prop.SetValue(t, row[col]);
                    }
                }
                list.Add(t);
            }
            return list;
        }

        /// <summary>
        /// DataTable 转 JSON
        /// </summary>
        public static string ToJson(this DataTable dt)
        {
            return JsonSerializer.Serialize(dt);
        }
    }
}
