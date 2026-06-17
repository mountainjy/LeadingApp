// 账号
export const validateUsername = (val) => {
  if (!val) return '请输入账号'
  return true
}

// 密码
export const validatePwd = (val) => {
  if (!val) return '请输入密码'
  if (val.length < 6) return '密码长度不能小于6位'
  return true
}
