import axios from 'axios'
import { ElMessage } from 'element-plus'
import useUserStore from '@/store/modules/user'

const service = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: 10000
})

// 请求拦截器：附加Token
service.interceptors.request.use(
  config => {
    const userStore = useUserStore()
    if (userStore.token) {
      config.headers.Authorization = `Bearer ${userStore.token}`
    }
    return config
  },
  error => Promise.reject(error)
)

// 响应拦截器：统一错误处理、权限拦截
service.interceptors.response.use(
  res => res.data,
  error => {
    const { response } = error
    if (response?.status === 403) {
      ElMessage.error('权限不足，禁止访问')
    } else if (response?.status === 401) {
      ElMessage.warning('登录已失效，请重新登录')
      const userStore = useUserStore()
      userStore.logout()
    } else {
      ElMessage.error('请求异常')
    }
    return Promise.reject(error)
  }
)

export default service
