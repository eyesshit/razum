import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { useAuthStore } from './stores/auth'
import router from './router'

import './assets/main.css'

import App from './App.vue'
import { useEventsStore } from './stores/events'

const app = createApp(App)

app.use(createPinia())
app.use(router)

const auth = useAuthStore()
auth.loadFromStorage()
auth.logout()

app.mount('#app')
