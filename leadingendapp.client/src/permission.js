import router from './router'
import { useUserStore } from '@/store/modules/user'
import { useMenuStore } from '@/store/modules/menu'
import { resetRouter } from '@/router'
import { ElLoading } from 'element-plus'

let loadingInstance = null

router.beforeEach(async (to, from, next) => {
  loadingInstance = ElLoading.service({ text: '页面加载中...' })
  const userStore = useUserStore()
  const menuStore = useMenuStore()
  const token = userStore.token

  // 未登录
  if (!token) {
    if (to.path === '/login') {
      next()
    } else {
      next(`/login?redirect=${to.path}`)
    }
  } else {
    // 已登录禁止进入登录页
    if (to.path === '/login') {
      next('/')
    } else {
      // 无动态路由 → 请求菜单并挂载
      if (menuStore.sidebarRoutes.length === 0) {
        try {
          const asyncRoutes = await menuStore.generateRoutes()
          // 动态添加路由
          asyncRoutes.forEach(route => {
            router.addRoute(route)
          })
          // 重新进入当前路由
          next({ ...to, replace: true })
        } catch (error) {
          // 异常则退出登录
          userStore.logout()
          resetRouter()
          next('/login')
        }
      } else {
        next()
      }
    }
  }
})

router.afterEach(() => {
  loadingInstance?.close()
})
