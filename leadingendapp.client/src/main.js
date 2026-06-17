import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import pinia from './store'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import * as ElementPlusIconsVue from '@element-plus/icons-vue'

// 路由守卫（必须在挂载前引入）
import './permission'
// 全局样式
import '@/assets/styles/reset.scss'
import '@/assets/styles/global.scss'

const app = createApp(App)

// 全局注册 Element Plus 所有图标
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}

// 挂载插件
app.use(pinia)
app.use(router)
app.use(ElementPlus)

app.mount('#app')
