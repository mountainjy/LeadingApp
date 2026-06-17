<template>
  <div class="login-box">
    <el-card class="login-card">
      <h2 class="title">低代码平台登录</h2>
      <el-form ref="loginRef" :model="loginForm" label-width="80px">
        <el-form-item label="账号" prop="UserName">
          <el-input v-model="loginForm.UserName" placeholder="请输入账号"></el-input>
        </el-form-item>
        <el-form-item label="密码" prop="Password">
          <el-input v-model="loginForm.Password" type="password" placeholder="请输入密码"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" class="login-btn" @click="handleLogin">登 录</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '@/api/user'
import { useUserStore } from '@/store/modules/user'
import { ElMessage } from 'element-plus'

const router = useRouter()
const userStore = useUserStore()
const loginRef = ref(null)
const loginForm = ref({
  UserName: 'admin',
  Password: '123456'
})

const handleLogin = async () => {
  const res = await login(loginForm.value)
  if (res.code !== 200) {
    ElMessage.error(res.msg)
    return
  }
  // 保存登录信息
  userStore.setLoginInfo(res.data.Token, res.data)
  ElMessage.success('登录成功')
  router.push('/')
}
</script>

<style lang="scss">
  .login-box {
    width: 100%;
    height: 100%;
    background: #f5f7fa;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .login-card {
    width: 400px;
    padding: 40px;
  }

  .title {
    text-align: center;
    margin-bottom: 30px;
  }

  .login-btn {
    width: 100%;
  }
</style>
