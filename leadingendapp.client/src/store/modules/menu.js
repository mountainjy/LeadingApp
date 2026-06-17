import { defineStore } from 'pinia'
import { getRouters } from '@/api/menu'
import Layout from '@/layout/index.vue'

// 组件加载：无指定组件 → 使用低代码通用列表模板
const loadComponent = (componentPath) => {
  if (!componentPath) {
    return () => import('@/components/Common/ListTemplate.vue')
  }
  return () => import(`@/views/${componentPath}.vue`)
}

// 后端菜单数据 转为 Vue 路由规则
export function filterAsyncRoutes(menuList) {
  const res = []
  menuList.forEach(menu => {
    const route = {
      path: menu.path,
      name: menu.path.replace(/\//g, ''),
      meta: {
        title: menu.menuName,
        icon: menu.icon,
        perms: menu.perms
      }
    }

    // 一级菜单挂载布局组件
    if (menu.parentId === 0) {
      route.component = Layout
      route.children = []
      // 子路由
      const childRoute = {
        path: '',
        component: loadComponent(menu.component),
        meta: route.meta
      }
      route.children.push(childRoute)
    } else {
      route.component = loadComponent(menu.component)
    }

    // 递归子菜单
    if (menu.children && menu.children.length) {
      route.children = filterAsyncRoutes(menu.children)
    }
    res.push(route)
  })
  return res
}

export const useMenuStore = defineStore('menu', {
  state: () => ({
    routes: [],
    sidebarRoutes: []
  }),
  actions: {
    // 生成动态路由
    async generateRoutes() {
      const res = await getRouters()
      const asyncRoutes = filterAsyncRoutes(res.data)
      this.sidebarRoutes = asyncRoutes
      this.routes = asyncRoutes
      return asyncRoutes
    },
    // 清空路由
    clearRoutes() {
      this.routes = []
      this.sidebarRoutes = []
    }
  }
})
