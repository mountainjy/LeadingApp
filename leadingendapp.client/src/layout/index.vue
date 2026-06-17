<template>
  <div class="layout-wrap">
    <!-- 左侧侧边栏 -->
    <div class="sidebar">
      <Sidebar />
    </div>
    <!-- 右侧主区域 -->
    <div class="main-box">
      <LayoutHeader />
      <div class="page-content">
        <router-view />
      </div>
    </div>
  </div>
</template>

<script setup>
  defineOptions({
    name: 'LayoutWrap'
  })
  // 引入布局内部子组件
  import Sidebar from '@/components/Sidebar/index.vue'
  import LayoutHeader from '@/components/Header.vue'
</script>

<style lang="scss" scoped>
  .layout-wrap {
    display: flex;
    height: 100vh;
    overflow: hidden;
  }

  .sidebar {
    width: 220px;
    flex-shrink: 0;
  }

  .main-box {
    flex: 1;
    display: flex;
    flex-direction: column;
    overflow: hidden;
  }

  .page-content {
    flex: 1;
    overflow-y: auto;
    background: #f5f7fa;
  }
</style>
