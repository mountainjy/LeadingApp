<template>
  <div class="layout-wrap">
    <div class="sidebar">
      <Sidebar />
    </div>
    <div class="main-wrap">
      <Header />
      <div class="main-content">
        <router-view />
      </div>
    </div>
  </div>
</template>

<script setup>
import Sidebar from '@/components/Layout/Sidebar/index.vue'
import Header from '@/components/Layout/Header.vue'
</script>

<style lang="scss">
  .layout-wrap {
    display: flex;
    height: 100%;
  }

  .sidebar {
    width: 220px;
    background: #304156;
  }

  .main-wrap {
    flex: 1;
    display: flex;
    flex-direction: column;
    overflow: hidden;
  }

  .main-content {
    flex: 1;
    overflow: auto;
  }
</style>
