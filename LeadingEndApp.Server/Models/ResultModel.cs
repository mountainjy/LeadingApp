namespace LeadingEndApp.Server.Models
{
    public class ResultModel<T>
    {
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ResultModel<T> Success(T data, string msg = "操作成功")
        {
            return new ResultModel<T> { Code = 200, Msg = msg, Data = data };
        }

        public static ResultModel<T> Fail(string msg = "操作失败")
        {
            return new ResultModel<T> { Code = 500, Msg = msg };
        }

        public static ResultModel<T> NoPermission()
        {
            return new ResultModel<T> { Code = 403, Msg = "无访问权限" };
        }
    }
}
