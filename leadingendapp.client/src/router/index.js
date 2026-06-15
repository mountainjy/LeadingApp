import { createRouter, createWebHistory } from 'vue-router'
import Layout from '@/layout/index.vue' // 你的主布局（侧边栏+顶部）

// 静态路由（不需要权限、每个人都能访问）
export const constantRoutes = [
  {
    path: '/login',
    component: () => import('@/views/login/index.vue'),
    hidden: true
  },
  {
    path: '/',
    component: Layout,
    redirect: '/dashboard',
    children: [
      {
        path: 'dashboard',
        component: () => import('@/views/dashboard/index.vue'),
        name: 'Dashboard',
        meta: { title: '首页', icon: 'House', affix: true }
      }
    ]
  }
]

// 创建路由
const router = createRouter({
  history: createWebHistory(import.meta.env.VITE_APP_BASE_API),
  routes: constantRoutes // 初始只放静态路由
})

// 重置路由方法（退出登录时使用）
export function resetRouter() {
  const newRouter = createRouter({
    history: createWebHistory(import.meta.env.VITE_APP_BASE_API),
    routes: constantRoutes
  })
  router.matcher = newRouter.matcher
}

export default router
