<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const role = ref('participant')
const email = ref('')
const password = ref('')
const username = ref('')

function handleRegister() {
  router.push('/profile')
}
</script>

<template>
  <div class="flex flex-col items-center justify-center flex-1 gap-4">
    <div class="glass-card w-96 flex flex-col gap-5 p-8">
      <div class="text-center">
        <h2 class="text-white text-2xl font-medium">Регистрация</h2>
        <p class="text-white/40 text-sm mt-1">Создайте аккаунт на платформе</p>
      </div>

      <div class="flex gap-2">
        <button
          @click="role = 'participant'"
          :class="[
            'flex-1 py-2 rounded-xl text-sm transition-colors border',
            role === 'participant'
              ? 'bg-purple-500/30 border-purple-500/50 text-purple-300'
              : 'bg-white/5 border-white/10 text-white/50 hover:bg-white/10',
          ]"
        >
          Участник
        </button>
        <button
          @click="role = 'organizer'"
          :class="[
            'flex-1 py-2 rounded-xl text-sm transition-colors border',
            role === 'organizer'
              ? 'bg-purple-500/30 border-purple-500/50 text-purple-300'
              : 'bg-white/5 border-white/10 text-white/50 hover:bg-white/10',
          ]"
        >
          Организатор
        </button>
      </div>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Имя</label>
        <input v-model="username" type="text" placeholder="Иван Иванов" class="glass-input" />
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
        @click="handleRegister"
        class="w-full bg-purple-600 hover:bg-purple-500 transition-colors rounded-xl py-3 text-white text-sm font-medium mt-2"
      >
        Зарегистрироваться
      </button>
    </div>

    <div class="flex gap-2 text-sm text-white/40">
      <span>Уже есть аккаунт?</span>
      <span
        @click="router.push('/login')"
        class="text-purple-400 cursor-pointer hover:text-purple-300 transition-colors"
        >Войти</span
      >
    </div>
  </div>
</template>
