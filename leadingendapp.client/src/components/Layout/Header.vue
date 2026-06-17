<template>
  <div class="header">
    <div class="title">{{ $route.meta.title || '低代码平台' }}</div>
    <div class="user-info">
      <span>{{ userInfo.userName }}</span>
      <el-button text @click="handleLogout">退出登录</el-button>
    </div>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useUserStore } from '@/store/modules/user'
import { resetRouter } from '@/router'

const router = useRouter()
const userStore = useUserStore()
const userInfo = userStore.userInfo

// 退出登录
const handleLogout = () => {
  userStore.logout()
  resetRouter()
  router.push('/login')
}
</script>

<style lang="scss">
  .header {
    height: 60px;
    line-height: 60px;
    padding: 0 20px;
    background: #fff;
    display: flex;
    justify-content: space-between;
    border-bottom: 1px solid #eee;
  }
</style>
