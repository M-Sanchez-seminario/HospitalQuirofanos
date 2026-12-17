import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './app/router'
import './style.css'
import './shared/composables/useTema'

const app = createApp(App)

app.use(createPinia())
app.use(router)

app.mount('#app')
