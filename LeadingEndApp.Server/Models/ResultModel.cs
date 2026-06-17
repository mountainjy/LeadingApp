namespace LeadingEndApp.Server.Models
{
    /// <summary>
    /// 全局统一返回模型
    /// </summary>
    public class ResultModel<T>
    {
        public int Code { get; set; }
        public string Msg { get; set; } = string.Empty;
        public T? Data { get; set; }

        #region 快捷方法
        public static ResultModel<T> Success(T data, string msg = "请求成功")
        {
            return new ResultModel<T> { Code = 200, Msg = msg, Data = data };
        }

        public static ResultModel<T> Fail(string msg = "请求失败")
        {
            return new ResultModel<T> { Code = 500, Msg = msg };
        }

        public static ResultModel<T> Unauthorized(string msg = "登录已失效，请重新登录")
        {
            return new ResultModel<T> { Code = 401, Msg = msg };
        }

        public static ResultModel<T> NoPermission(string msg = "暂无操作权限")
        {
            return new ResultModel<T> { Code = 403, Msg = msg };
        }
        #endregion
    }
}
