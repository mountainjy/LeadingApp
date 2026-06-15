using LeadingEndApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LeadingEndApp.Server.Filters
{
    public class PermissionFilter : IActionFilter
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public PermissionFilter(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 获取接口标记的权限码
            var permAttr = context.ActionDescriptor.EndpointMetadata
                .OfType<PermissionAttribute>().FirstOrDefault();
            if (permAttr == null) return;

            // 从JWT中获取当前用户权限集合
            var httpContext = _httpContextAccessor.HttpContext!;
            var userPerms = httpContext.User.Claims.FirstOrDefault(c => c.Type == "Perms")?.Value ?? "";
            var permList = userPerms.Split(',', StringSplitOptions.RemoveEmptyEntries);

            // 后端强制校验权限
            if (!permList.Contains(permAttr.PermCode))
            {
                context.Result = new JsonResult(ResultModel<object>.NoPermission());
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
