<template>
  <div class="page-container">
    <!-- 主表查询 -->
    <SearchForm @search="loadMasterList" />

    <!-- 主表按钮 -->
    <div class="btn-group">
      <el-button type="primary" @click="openMasterAdd">新增主单据</el-button>
    </div>

    <!-- 主表 -->
    <el-table :data="masterTable" border stripe @row-click="handleRowClick">
      <el-table-column label="单据ID" prop="Id" width="100" />
      <el-table-column label="单据名称" prop="OrderName" />
      <el-table-column label="操作" width="220">
        <template #default="scope">
          <el-button size="small" @click="openMasterEdit(scope.row)">编辑</el-button>
          <el-button size="small" type="danger" @click="delMaster(scope.row.Id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 子表明细区域 -->
    <div style="margin-top:20px">
      <h3>单据明细</h3>
      <div class="btn-group">
        <el-button type="success" @click="openDetailAdd" :disabled="!currentMasterId">新增明细</el-button>
      </div>
      <el-table :data="detailTable" border stripe>
        <el-table-column label="明细ID" prop="Id" width="100" />
        <el-table-column label="产品名称" prop="ProductName" />
        <el-table-column label="数量" prop="Qty" />
        <el-table-column label="操作" width="150">
          <template #default="scope">
            <el-button size="small" @click="openDetailEdit(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" @click="delDetail(scope.row.Id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- 主表弹窗 -->
    <EditModal v-model:visible="masterVisible" :form-data="masterForm" @submit="saveMaster" />
    <!-- 子表明细弹窗 -->
    <EditModal v-model:visible="detailVisible" :form-data="detailForm" @submit="saveDetail" />
  </div>
</template>

<script setup>
defineOptions({ name: 'CommonDetailTemplate' })
import { ref, onMounted } from 'vue'
import { getCommonList, commonOperate } from '@/api/common'
import SearchForm from './SearchForm.vue'
import EditModal from './EditModal.vue'
import { ElMessage } from 'element-plus'

// 主表数据
const masterTable = ref([])
const masterVisible = ref(false)
const masterForm = ref({})
const currentMasterId = ref(null)

// 子表明细
const detailTable = ref([])
const detailVisible = ref(false)
const detailForm = ref({})

// 加载主表列表
const loadMasterList = async () => {
  const res = await getCommonList({
    ProcName: 'Proc_Master_GetList',
    Params: JSON.stringify({})
  })
  masterTable.value = res.data
  detailTable.value = []
  currentMasterId.value = null
}

// 点击主表行加载明细
const handleRowClick = async (row) => {
  currentMasterId.value = row.Id
  const res = await getCommonList({
    ProcName: 'Proc_Detail_GetByMasterId',
    Params: JSON.stringify({ MasterId: row.Id })
  })
  detailTable.value = res.data
}

// 主表增改删
const openMasterAdd = () => {
  masterForm.value = {}
  masterVisible.value = true
}
const openMasterEdit = (row) => {
  masterForm.value = { ...row }
  masterVisible.value = true
}
const saveMaster = async (data) => {
  await commonOperate({
    ProcName: 'Proc_Master_Save',
    Params: JSON.stringify(data)
  })
  ElMessage.success('保存成功')
  masterVisible.value = false
  loadMasterList()
}
const delMaster = async (id) => {
  await commonOperate({
    ProcName: 'Proc_Master_Delete',
    Params: JSON.stringify({ Id: id })
  })
  ElMessage.success('删除成功')
  loadMasterList()
}

// 子表明细增改删
const openDetailAdd = () => {
  detailForm.value = { MasterId: currentMasterId.value }
  detailVisible.value = true
}
const openDetailEdit = (row) => {
  detailForm.value = { ...row }
  detailVisible.value = true
}
const saveDetail = async (data) => {
  await commonOperate({
    ProcName: 'Proc_Detail_Save',
    Params: JSON.stringify(data)
  })
  ElMessage.success('明细保存成功')
  detailVisible.value = false
  handleRowClick({ Id: currentMasterId.value })
}
const delDetail = async (id) => {
  await commonOperate({
    ProcName: 'Proc_Detail_Delete',
    Params: JSON.stringify({ Id: id })
  })
  ElMessage.success('明细删除成功')
  handleRowClick({ Id: currentMasterId.value })
}

onMounted(() => loadMasterList())
</script>

<style lang="scss" scoped>
.btn-group {
  margin: 12px 0;
}
</style>
