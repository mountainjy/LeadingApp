using LeadingEndApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LeadingEndApp.Server.Filters
{
    /// <summary>
    /// 全局权限校验过滤器
    /// </summary>
    public class PermissionFilter : IActionFilter
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PermissionFilter(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 获取当前接口标记的权限码
            var permAttr = context.ActionDescriptor.EndpointMetadata
                .OfType<PermissionAttribute>()
                .FirstOrDefault();

            // 无权限标记直接放行
            if (permAttr == null) return;

            var httpContext = _httpContextAccessor.HttpContext!;
            // 从JWT获取用户权限集合
            var permClaim = httpContext.User.Claims.FirstOrDefault(c => c.Type == "Perms");
            if (permClaim == null)
            {
                context.Result = new JsonResult(ResultModel<object>.Unauthorized());
                return;
            }

            var userPerms = permClaim.Value.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (!userPerms.Contains(permAttr.PermCode))
            {
                context.Result = new JsonResult(ResultModel<object>.NoPermission());
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
