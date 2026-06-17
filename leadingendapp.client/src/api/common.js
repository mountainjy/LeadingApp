import request from './request'

// 通用查询
export function getCommonList(data) {
  return request({
    url: '/Common/list',
    method: 'post',
    data
  })
}

// 通用增删改
export function commonOperate(data) {
  return request({
    url: '/Common/operate',
    method: 'post',
    data
  })
}
