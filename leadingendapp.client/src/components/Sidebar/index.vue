<template>
  <el-scrollbar style="height:100%">
    <el-menu mode="vertical"
             theme="dark"
             router
             :default-active="$route.path">
      <SidebarItem v-for="menu in sidebarList" :key="menu.path" :item="menu" />
    </el-menu>
  </el-scrollbar>
</template>

<script setup>
  defineOptions({ name: 'LayoutSidebar' })
  import { computed } from 'vue'
  import { useMenuStore } from '@/store/modules/menu'
  import SidebarItem from './SidebarItem.vue'

  const menuStore = useMenuStore()
  const sidebarList = computed(() => menuStore.sidebarRoutes)
</script>
