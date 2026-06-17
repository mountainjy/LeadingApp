import request from './request'

// 获取当前用户路由菜单
export function getRouters() {
  return request({
    url: '/Menu/getRouters',
    method: 'get'
  })
}
