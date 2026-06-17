<template>
  <div>
    <!-- 多级子菜单 -->
    <el-sub-menu v-if="item.children && item.children.length" :index="item.path">
      <template #title>
        <el-icon><component :is="item.meta.icon" /></el-icon>
        <span>{{ item.meta.title }}</span>
      </template>
      <sidebar-item v-for="child in item.children"
                    :key="child.path"
                    :item="child" />
    </el-sub-menu>

    <!-- 一级菜单 -->
    <el-menu-item v-else :index="item.path">
      <el-icon><component :is="item.meta.icon" /></el-icon>
      <span>{{ item.meta.title }}</span>
    </el-menu-item>
  </div>
</template>

<script setup>
  const props = defineProps({
    item: {
      type: Object,
      required: true
    }
  })
</script>
