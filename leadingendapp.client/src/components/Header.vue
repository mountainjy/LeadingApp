<template>
  <div class="header">
    <div class="page-title">{{ $route.meta.title || '低代码平台' }}</div>
    <div class="user-action">
      <span>{{ userInfo.userName }}</span>
      <el-button text type="danger" @click="logout">退出登录</el-button>
    </div>
  </div>
</template>

<script setup>
  defineOptions({ name: 'LayoutHeader' })
  import { useRouter } from 'vue-router'
  import { useUserStore } from '@/store/modules/user'
  import { resetRouter } from '@/router'

  const router = useRouter()
  const userStore = useUserStore()
  const userInfo = userStore.userInfo

  const logout = () => {
    userStore.logout()
    resetRouter()
    router.push('/login')
  }
</script>

<style lang="scss" scoped>
  .header {
    height: 60px;
    line-height: 60px;
    padding: 0 20px;
    background: #fff;
    display: flex;
    justify-content: space-between;
    border-bottom: 1px solid #e6e6e6;
  }
</style>
