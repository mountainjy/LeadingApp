import router from './router'
import useUserStore from '@/store/modules/user'
import useMenuStore from '@/store/modules/menu'
import { ElLoading } from 'element-plus'

let loadingInstance

// 路由守卫
router.beforeEach(async (to, from, next) => {
  loadingInstance = ElLoading.service({ text: '加载中...' })

  const userStore = useUserStore()
  const menuStore = useMenuStore()
  const token = userStore.token

  if (!token) {
    // 未登录 → 去登录页
    next(`/login?redirect=${to.path}`)
  } else {
    if (to.path === '/login') {
      next('/')
    } else {
      // 已登录，判断是否加载过菜单
      if (menuStore.sidebarRoutes.length === 0) {
        try {
          // 1. 从后端获取动态路由
          const asyncRoutes = await menuStore.generateRoutes()

          // 2. 【核心】动态添加路由
          asyncRoutes.forEach(route => {
            router.addRoute(route)
          })

          // 3. 确保路由挂载完成
          next({ ...to, replace: true })
        } catch (error) {
          next(`/login?redirect=${to.path}`)
        }
      } else {
        next()
      }
    }
  }
  loadingInstance.close()
})

router.afterEach(() => {
  loadingInstance?.close()
})
