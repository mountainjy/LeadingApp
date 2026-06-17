namespace LeadingEndApp.Server.Dto.Output
{
    /// <summary>
    /// 前端动态路由输出DTO
    /// </summary>
    public class RouterDto
    {
        public int Id { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Component { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int ParentId { get; set; }
        public int Sort { get; set; }
        public string Perms { get; set; } = string.Empty;
        public List<RouterDto> Children { get; set; } = new List<RouterDto>();
    }
}
