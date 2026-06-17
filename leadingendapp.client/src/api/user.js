import request from './request'

// 登录
export function login(data) {
  return request({
    url: '/User/login',
    method: 'post',
    data
  })
}

// 获取用户列表
export function getUserList() {
  return request({
    url: '/User/list',
    method: 'get'
  })
}
