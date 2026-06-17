const KEY_TOKEN = 'lowcode_token'
const KEY_USER = 'lowcode_user_info'

// Token 操作
export const setToken = (token) => {
  localStorage.setItem(KEY_TOKEN, token)
}
export const getToken = () => {
  return localStorage.getItem(KEY_TOKEN) || ''
}
export const removeToken = () => {
  localStorage.removeItem(KEY_TOKEN)
}

// 用户信息
export const setUserInfo = (info) => {
  localStorage.setItem(KEY_USER, JSON.stringify(info))
}
export const getUserInfo = () => {
  const str = localStorage.getItem(KEY_USER)
  return str ? JSON.parse(str) : {}
}
export const removeUserInfo = () => {
  localStorage.removeItem(KEY_USER)
}

// 清空全部
export const clearStorage = () => {
  removeToken()
  removeUserInfo()
}
