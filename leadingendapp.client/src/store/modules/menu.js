import { defineStore } from 'pinia'
import { getRouters } from '@/api/menu' // 后端获取菜单接口
import { constantRoutes } from '@/router'
import Layout from '@/layout/index.vue'

// 后端数据 → 前端路由 转换
function loadComponent(component) {
  // 低代码核心：如果后端没指定组件 → 使用通用CRUD组件
  if (!component) {
    return import('@/components/Common/ListTemplate.vue')
  }
  // 有指定组件 → 加载对应页面
  return import(`@/views/${component}.vue`)
}

// 把后端菜单 转成 前端路由
export function filterAsyncRoutes(menus) {
  const res = []
  menus.forEach(menu => {
    const route = {
      path: menu.path,
      component: menu.parentId === 0 ? Layout : undefined, // 一级菜单使用布局
      name: menu.path.charAt(0).toUpperCase() + menu.path.slice(1),
      meta: {
        title: menu.menuName,
        icon: menu.icon,
        perms: menu.perms // 权限标识
      },
      children: []
    }

    // 动态加载组件（低代码核心）
    if (menu.component || !menu.children?.length) {
      route.component = loadComponent(menu.component)
    }

    // 递归处理子菜单
    if (menu.children && menu.children.length) {
      route.children = filterAsyncRoutes(menu.children)
    }

    res.push(route)
  })
  return res
}

const useMenuStore = defineStore('menu', {
  state: () => ({
    routes: [], // 全部路由
    sidebarRoutes: [] // 侧边栏菜单
  }),

  actions: {
    // 获取后端菜单 + 生成动态路由
    async generateRoutes() {
      // 1. 请求后端菜单
      const { data } = await getRouters()

      // 2. 转成Vue路由格式
      const asyncRoutes = filterAsyncRoutes(data)

      // 3. 合并静态+动态路由
      this.routes = constantRoutes.concat(asyncRoutes)
      this.sidebarRoutes = asyncRoutes

      return asyncRoutes
    },

    // 清空路由（退出登录）
    setRoutes(routes) {
      this.routes = routes
      this.sidebarRoutes = routes
    }
  }
})

export default useMenuStore
