using LeadingEndApp.Server.Filters;
using Microsoft.AspNetCore.Mvc;

namespace LeadingEndApp.Server.Controllers
{
    /// <summary>
    /// 控制器基类
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [ServiceFilter(typeof(PermissionFilter))] // 全局挂载权限过滤器
    public class BaseController : ControllerBase
    {
    }
}
