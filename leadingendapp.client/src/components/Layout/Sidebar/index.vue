<template>
  <el-scrollbar style="height: 100%">
    <el-menu mode="vertical"
             theme="dark"
             :default-active="$route.path"
             router>
      <SidebarItem v-for="item in routes"
                   :key="item.path"
                   :item="item" />
    </el-menu>
  </el-scrollbar>
</template>

<script setup>
  import { computed } from 'vue'
  import { useMenuStore } from '@/store/modules/menu'
  import SidebarItem from './SidebarItem.vue'

  const menuStore = useMenuStore()
  const routes = computed(() => menuStore.sidebarRoutes)
</script>
