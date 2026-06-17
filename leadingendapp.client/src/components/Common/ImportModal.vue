<template>
  <el-dialog v-model="visible" title="数据导入" width="500px">
    <el-upload ref="uploadRef"
               :action="''"
               :auto-upload="false"
               :on-change="handleFileChange"
               drag>
      <el-icon size="40"><UploadFilled /></el-icon>
      <div class="el-upload__text">拖拽Excel文件到此处，或点击上传</div>
    </el-upload>
    <div style="margin-top:10px">
      <el-button text @click="downloadTemplate">下载导入模板</el-button>
    </div>
    <template #footer>
      <el-button @click="visible = false">取消</el-button>
      <el-button type="primary" @click="submitImport" :loading="loading">导入</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
  defineOptions({ name: 'CommonImportModal' })
  import { ref, defineProps, defineEmits } from 'vue'
  import { UploadFilled } from '@element-plus/icons-vue'
  import { ElMessage } from 'element-plus'
  import { parseExcel } from '@/utils/file'

  const props = defineProps({
    visible: Boolean
  })
  const emit = defineEmits(['update:visible', 'import-success'])
  const uploadRef = ref(null)
  const loading = ref(false)
  let targetFile = null

  // 监听文件
  const handleFileChange = (file) => {
    const suffix = file.name.split('.').pop()
    if (!['xlsx', 'xls'].includes(suffix)) {
      ElMessage.error('仅支持 xls / xlsx 文件')
      uploadRef.value.clearFiles()
      return
    }
    targetFile = file.raw
  }

  // 下载模板（可对接后端下载接口）
  const downloadTemplate = () => {
    ElMessage.info('模板下载接口待实现')
  }

  // 导入解析
  const submitImport = async () => {
    if (!targetFile) {
      ElMessage.warning('请选择Excel文件')
      return
    }
    loading.value = true
    try {
      const res = await parseExcel(targetFile)
      emit('import-success', res)
      ElMessage.success('文件解析完成')
      emit('update:visible', false)
    } catch (err) {
      ElMessage.error('文件解析失败')
    } finally {
      loading.value = false
    }
  }
</script>
