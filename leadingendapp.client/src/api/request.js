import axios from 'axios'
import { ElMessage } from 'element-plus'
import { getToken, clearStorage } from '@/utils/storage'
import router from '@/router'

const service = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  timeout: 10000
})

// 请求拦截器
service.interceptors.request.use(
  (config) => {
    const token = getToken()
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

// 响应拦截器
service.interceptors.response.use(
  (res) => {
    return res.data
  },
  (error) => {
    const { response } = error
    if (!response) {
      ElMessage.error('网络异常，请检查网络')
      return Promise.reject(error)
    }

    switch (response.status) {
      case 401:
        ElMessage.warning('登录已失效，请重新登录')
        clearStorage()
        router.push('/login')
        break
      case 403:
        ElMessage.error('权限不足，禁止操作')
        break
      case 500:
        ElMessage.error('服务器异常')
        break
      default:
        ElMessage.error('请求失败')
    }
    return Promise.reject(error)
  }
)

export default service
