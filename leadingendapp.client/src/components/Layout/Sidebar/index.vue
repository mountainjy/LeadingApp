<template>
  <el-scrollbar>
    <el-menu :default-active="activeMenu"
             mode="vertical"
             theme="dark">
      <sidebar-item v-for="route in routes"
                    :key="route.path"
                    :item="route" />
    </el-menu>
  </el-scrollbar>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import useMenuStore from '@/store/modules/menu'
import SidebarItem from './SidebarItem.vue'

const route = useRoute()
const menuStore = useMenuStore()

const routes = computed(() => menuStore.sidebarRoutes)
const activeMenu = computed(() => route.path)
</script>
