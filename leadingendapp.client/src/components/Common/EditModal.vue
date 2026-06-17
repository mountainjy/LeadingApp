<template>
  <el-dialog v-model="visible" title="编辑数据" width="600px" @close="handleClose">
    <el-form ref="formRef" :model="formData" label-width="100px">
      <el-form-item label="名称" prop="Name" rules="[{ required: true, message: '请输入名称' }]">
        <el-input v-model="formData.Name"></el-input>
      </el-form-item>
      <el-form-item label="备注" prop="Remark">
        <el-input v-model="formData.Remark" type="textarea" rows="3"></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="visible = false">取消</el-button>
      <el-button type="primary" @click="submitForm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
  defineOptions({ name: 'CommonEditModal' })
  import { ref, defineEmits, defineProps, nextTick } from 'vue'

  const props = defineProps({
    visible: {
      type: Boolean,
      default: false
    },
    formData: {
      type: Object,
      default: () => ({})
    }
  })
  const emit = defineEmits(['update:visible', 'submit'])

  const formRef = ref(null)

  // 提交校验
  const submitForm = async () => {
    await formRef.value.validate((valid) => {
      if (valid) {
        emit('submit', { ...props.formData })
      }
    })
  }

  // 关闭清空校验
  const handleClose = () => {
    formRef.value?.clearValidate()
    emit('update:visible', false)
  }
</script>
