import request from './request'

// 获取当前用户动态菜单/路由
export function getRouters() {
  return request({
    url: '/api/Menu/getRouters',
    method: 'get'
  })
}
