<template>
  <el-form :model="searchForm" inline label-width="80px">
    <!-- 可自行扩展查询字段，示例2个通用条件 -->
    <el-form-item label="名称">
      <el-input v-model="searchForm.name" placeholder="请输入名称" clearable></el-input>
    </el-form-item>
    <el-form-item label="状态">
      <el-select v-model="searchForm.status" placeholder="全部" clearable>
        <el-option label="启用" value="1"></el-option>
        <el-option label="禁用" value="0"></el-option>
      </el-select>
    </el-form-item>
    <el-form-item>
      <el-button type="primary" @click="handleSearch">查询</el-button>
      <el-button @click="handleReset">重置</el-button>
    </el-form-item>
  </el-form>
</template>

<script setup>
defineOptions({ name: 'CommonSearchForm' })
import { ref, defineEmits } from 'vue'

const emit = defineEmits(['search'])
const searchForm = ref({
  name: '',
  status: ''
})

// 查询
const handleSearch = () => {
  emit('search', { ...searchForm.value })
}
// 重置
const handleReset = () => {
  searchForm.value = { name: '', status: '' }
  emit('search', { ...searchForm.value })
}
</script>
