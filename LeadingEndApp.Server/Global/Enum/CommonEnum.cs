namespace LeadingEndApp.Server.Global.Enum
{
    public class CommonEnum
    {
        /// <summary>
        /// 操作类型
        /// </summary>
        public enum OperateType
        {
            Add = 1,
            Edit = 2,
            Delete = 3,
            Query = 4
        }

        /// <summary>
        /// 数据状态
        /// </summary>
        public enum DataStatus
        {
            Normal = 0,
            Deleted = 1
        }
    }
}
