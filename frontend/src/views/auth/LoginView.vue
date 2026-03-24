<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()
const email = ref('')
const password = ref('')
const error = ref('')

function handleLogin() {
  if (email.value === 'observer@razum.ru') {
    router.push('/inspector')
  } else {
    router.push('/profile')
  }
}
</script>

<template>
  <div class="flex-1 flex flex-col items-center justify-center gap-4">
    <div class="glass-card w-96 flex flex-col gap-5 p-8">
      <div class="text-center">
        <h2 class="text-white text-2xl font-medium">Вход на платформу</h2>
        <p class="text-white/40 text-sm mt-1">Войдите в свой аккаунт</p>
      </div>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Почта</label>
        <input v-model="email" type="email" placeholder="example@mail.com" class="glass-input" />
      </div>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Пароль</label>
        <input v-model="password" type="password" placeholder="••••••••" class="glass-input" />
      </div>

      <button
        @click="handleLogin"
        class="w-full bg-purple-600 hover:bg-purple-500 transition-colors rounded-xl py-3 text-white text-sm font-medium"
      >
        Войти
      </button>
    </div>

    <div class="flex gap-2 text-sm text-white/40">
      <span>Нет аккаунта?</span>
      <span
        @click="router.push('/register')"
        class="text-purple-400 cursor-pointer hover:text-purple-300 transition-colors"
        >Зарегистрироваться</span
      >
    </div>
  </div>
</template>
