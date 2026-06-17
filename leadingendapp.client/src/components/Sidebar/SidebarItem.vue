<template>
  <!-- 有子菜单 -->
  <el-sub-menu v-if="item.children && item.children.length" :index="item.path">
    <template #title>
      <el-icon><component :is="item.meta.icon" /></el-icon>
      <span>{{ item.meta.title }}</span>
    </template>
    <SidebarItem v-for="child in item.children" :key="child.path" :item="child" />
  </el-sub-menu>

  <!-- 无子女单菜单 -->
  <el-menu-item v-else :index="item.path">
    <el-icon><component :is="item.meta.icon" /></el-icon>
    <span>{{ item.meta.title }}</span>
  </el-menu-item>
</template>

<script setup>
defineOptions({ name: 'SidebarItem' })
const props = defineProps({
  item: {
    type: Object,
    required: true
  }
})
</script>
