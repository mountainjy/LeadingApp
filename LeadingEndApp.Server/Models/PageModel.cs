namespace LeadingEndApp.Server.Models
{
    /// <summary>
    /// 通用分页模型
    /// </summary>
    public class PageModel
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 分页返回模型
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PageResult<T>
    {
        public int Total { get; set; }
        public List<T> List { get; set; } = new List<T>();
    }
}
