namespace LeadingEndApp.Server.Dto.Input
{
    /// <summary>
    /// 通用调用存储过程入参
    /// </summary>
    public class OperateProcDto
    {
        /// <summary>
        /// 存储过程名称
        /// </summary>
        public string ProcName { get; set; } = string.Empty;
        /// <summary>
        /// JSON格式参数
        /// </summary>
        public string Params { get; set; } = string.Empty;
    }
}
