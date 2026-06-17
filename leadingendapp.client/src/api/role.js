import request from './request'

export function getRoleList() {
  return request({
    url: '/Role/list',
    method: 'get'
  })
}
