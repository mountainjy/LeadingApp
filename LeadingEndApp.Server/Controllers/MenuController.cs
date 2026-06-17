using LeadingEndApp.Server.Dto.Output;
using LeadingEndApp.Server.Entity;
using LeadingEndApp.Server.Extensions;
using LeadingEndApp.Server.Filters;
using LeadingEndApp.Server.Helper;
using LeadingEndApp.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LeadingEndApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MenuController : BaseController
    {
        private readonly SqlProcHelper _sqlHelper;

        public MenuController(SqlProcHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        /// <summary>
        /// 获取当前用户动态路由菜单（前端核心接口）
        /// </summary>
        [HttpGet("getRouters")]
        [Permission("menu:view")]
        public IActionResult GetRouters()
        {
            // 从JWT取当前用户ID
            var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
            var param = new[] { new SqlParameter("@UserId", userId) };
            var dt = _sqlHelper.ExecuteQuery("Proc_Menu_GetUserMenu", param);
            var menuList = dt.ToList<SysMenu>();

            // 组装树形结构
            var treeList = BuildMenuTree(menuList, 0);
            return Ok(ResultModel<List<RouterDto>>.Success(treeList));
        }

        #region 递归构建树形菜单
        private List<RouterDto> BuildMenuTree(List<SysMenu> allMenu, int parentId)
        {
            var result = new List<RouterDto>();
            var children = allMenu.Where(m => m.ParentId == parentId).OrderBy(m => m.Sort).ToList();
            foreach (var item in children)
            {
                var dto = new RouterDto
                {
                    Id = item.Id,
                    MenuName = item.MenuName,
                    Path = item.Path,
                    Component = item.Component,
                    Icon = item.Icon,
                    ParentId = item.ParentId,
                    Sort = item.Sort,
                    Perms = item.Perms,
                    Children = BuildMenuTree(allMenu, item.Id)
                };
                result.Add(dto);
            }
            return result;
        }
        #endregion
    }
}
