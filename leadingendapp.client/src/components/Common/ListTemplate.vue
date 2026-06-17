<template>
  <div class="page-container">
    <div class="card-box">
      <!-- 查询区域 -->
      <SearchForm @search="onSearch" />

      <!-- 按钮组 -->
      <div class="btn-group">
        <el-button type="primary" @click="openAdd">新增</el-button>
        <el-button @click="openImport">导入</el-button>
      </div>

      <!-- 表格 -->
      <el-table :data="tableData" border stripe>
        <el-table-column prop="Id" label="ID" width="80" />
        <el-table-column prop="Name" label="名称" />
        <el-table-column label="操作" width="180">
          <template #default="scope">
            <el-button size="small" @click="openEdit(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(scope.row.Id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- 新增/编辑弹窗 -->
    <EditModal v-model:visible="editVisible" @submit="onSubmit" :form-data="formData" />
    <!-- 导入弹窗 -->
    <ImportModal v-model:visible="importVisible" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getCommonList, commonOperate } from '@/api/common'
import SearchForm from './SearchForm.vue'
import EditModal from './EditModal.vue'
import ImportModal from './ImportModal.vue'
import { ElMessage } from 'element-plus'

const tableData = ref([])
const editVisible = ref(false)
const importVisible = ref(false)
const formData = ref({})

// 查询列表
const loadList = async () => {
  const res = await getCommonList({
    ProcName: 'Proc_GetDataList',
    Params: JSON.stringify({})
  })
  tableData.value = res.data
}

// 搜索
const onSearch = () => {
  loadList()
}

// 新增
const openAdd = () => {
  formData.value = {}
  editVisible.value = true
}

// 编辑
const openEdit = (row) => {
  formData.value = { ...row }
  editVisible.value = true
}

// 提交
const onSubmit = async (data) => {
  await commonOperate({
    ProcName: 'Proc_SaveData',
    Params: JSON.stringify(data)
  })
  ElMessage.success('操作成功')
  editVisible.value = false
  loadList()
}

// 删除
const handleDelete = async (id) => {
  await commonOperate({
    ProcName: 'Proc_DeleteData',
    Params: JSON.stringify({ Id: id })
  })
  ElMessage.success('删除成功')
  loadList()
}

// 导入
const openImport = () => {
  importVisible.value = true
}

onMounted(() => {
  loadList()
})
</script>
