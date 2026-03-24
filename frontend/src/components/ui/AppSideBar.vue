<script setup>
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()

const navItems = [
  { icon: 'home', path: '/dashboard', alt: 'Главная' },
  { icon: 'profile', path: '/profile', alt: 'Профиль' },
  { icon: 'chartbar', path: '/rating', alt: 'Рейтинг' },
  { icon: 'calendar', path: '/events', alt: 'Мероприятия' },
]
</script>

<template>
  <div class="glass-card flex flex-col gap-2 items-center py-4 px-2 w-16 flex-shrink-0 mt-2 mr-3">
    <button
      v-for="item in navItems"
      :key="item.path"
      @click="router.push(item.path)"
      :class="[
        'w-10 h-10 rounded-xl flex items-center justify-center transition-colors',
        route.path === item.path
          ? 'bg-purple-500/30'
          : 'hover:bg-white/10 opacity-50 hover:opacity-100',
      ]"
      :title="item.alt"
    >
      <img :src="`/src/assets/img/${item.icon}.svg`" :alt="item.alt" class="w-5 h-5" />
    </button>
    <button
      @click="auth.logout()"
      class="w-10 h-10 mt-auto rounded-xl flex items-center justify-center transition-colors hover:bg-red-500/30"
      title="Выход"
    >
      <img src="/src/assets/img/logout.svg" alt="Выход" class="w-5 h-5" />
    </button>
  </div>
</template>
