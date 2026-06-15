<template>
  <div v-if="!item.hidden">
    <!-- 子菜单 -->
    <el-sub-menu v-if="item.children && item.children.length"
                 :index="item.path">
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
      <template #title @click="handleLink(item)" />
    </el-menu-item>
  </div>
</template>

<script setup>
import { defineProps, h } from 'vue'
import { useRouter } from 'vue-router'
const props = defineProps({ item: { type: Object, required: true } })
const router = useRouter()

const handleLink = (item) => {
  router.push(item.path)
}
</script>
