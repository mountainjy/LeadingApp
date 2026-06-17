import { defineStore } from 'pinia'
import { setToken, getToken, removeToken, setUserInfo, getUserInfo, removeUserInfo } from '@/utils/storage'

export const useUserStore = defineStore('user', {
  state: () => ({
    token: getToken() || '',
    userInfo: getUserInfo() || {}
  }),
  actions: {
    // 登录保存信息
    setLoginInfo(token, info) {
      this.token = token
      this.userInfo = info
      setToken(token)
      setUserInfo(info)
    },
    // 退出登录
    logout() {
      this.token = ''
      this.userInfo = {}
      removeToken()
      removeUserInfo()
    }
  }
})
