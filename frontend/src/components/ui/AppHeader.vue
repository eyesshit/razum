<script setup>
import { useAuthStore } from '@/stores/auth'
import { ref } from 'vue'

const showProfile = ref(false)
const showNotifications = ref(false)

const notifications = [
  { id: 1, text: 'Ваше участие в «Хакатон по ИИ» подтверждено', time: '5 мин назад', read: false },
  { id: 2, text: 'Новое мероприятие по направлению IT', time: '1 час назад', read: false },
  { id: 3, text: 'Вы поднялись на 2 позиции в рейтинге', time: '3 часа назад', read: true },
  { id: 4, text: 'Организатор Смирнов создал новый ивент', time: 'вчера', read: true },
]

const unreadCount = notifications.filter((n) => !n.read).length

function toggleProfile() {
  showProfile.value = !showProfile.value
  showNotifications.value = false
}

function toggleNotifications() {
  showNotifications.value = !showNotifications.value
  showProfile.value = false
}
const auth = useAuthStore()
</script>

<template>
  <div
    class="flex items-center justify-between w-full glass-card px-5 text-white h-16 flex-shrink-0"
  >
    <div class="flex items-center gap-3">
      <img src="../../assets/img/logo.svg" alt="logo" class="h-8" />
      <h1 class="text-lg font-medium">Платформа рейтинга активности</h1>
    </div>

    <div class="flex items-center gap-3">
      <button
        @click="toggleProfile"
        class="glass-inner px-3 py-2 flex gap-2 items-center rounded-xl text-sm hover:bg-white/10 transition-colors"
      >
        <div
          class="bg-purple-600 rounded-full w-7 h-7 flex items-center justify-center text-xs font-medium"
        >
          ИИ
        </div>
        Иван Иванов
      </button>

      <button
        @click="toggleNotifications"
        class="relative opacity-70 hover:opacity-100 transition-opacity"
      >
        <img src="../../assets/img/Notification.svg" alt="notif" class="h-7" />
        <span
          v-if="unreadCount > 0"
          class="absolute -top-1 -right-1 w-4 h-4 bg-purple-500 rounded-full text-xs flex items-center justify-center text-white font-medium"
          >{{ unreadCount }}</span
        >
      </button>
    </div>
  </div>

  <Teleport to="body">
    <div
      v-if="showProfile"
      class="fixed z-50 glass-card p-4 w-64 flex flex-col gap-3"
      style="backdrop-filter: blur(20px); top: 76px; right: 100px"
    >
      <div class="flex items-center gap-3">
        <div
          class="w-12 h-12 rounded-full bg-gradient-to-br from-purple-600 to-indigo-600 flex items-center justify-center text-white font-medium"
        >
          ИИ
        </div>
        <div>
          <p class="text-white font-medium text-sm">Иван Иванов</p>
          <p class="text-white/40 text-xs">Участник · Москва</p>
        </div>
      </div>

      <div class="border-t border-white/10 pt-3 flex flex-col gap-2">
        <div class="flex justify-between text-xs">
          <span class="text-white/40">Баллы</span>
          <span class="text-purple-400 font-medium">340</span>
        </div>
        <div class="flex justify-between text-xs">
          <span class="text-white/40">Место в рейтинге</span>
          <span class="text-white">#12</span>
        </div>
        <div class="flex justify-between text-xs">
          <span class="text-white/40">Уровень</span>
          <span class="text-white">Кандидат</span>
        </div>
        <div class="flex justify-between text-xs">
          <span class="text-white/40">Направление</span>
          <span class="text-white">IT</span>
        </div>
      </div>

      <div class="h-1.5 bg-white/10 rounded-full overflow-hidden">
        <div
          class="h-full bg-gradient-to-r from-purple-700 to-purple-400 rounded-full"
          style="width: 68%"
        ></div>
      </div>
      <p class="text-xs text-white/30 text-center">160 баллов до уровня Резервист</p>

      <button
        @click="auth.logout()"
        class="w-full glass-inner rounded-xl py-2 text-xs text-white/50 hover:bg-white/10 transition-colors"
      >
        Выйти
      </button>
    </div>
  </Teleport>

  <Teleport to="body">
    <div
      v-if="showNotifications"
      class="fixed z-50 glass-card p-4 w-80 flex flex-col gap-2"
      style="backdrop-filter: blur(20px); top: 76px; right: 16px"
    >
      <p class="text-xs text-white/40 uppercase tracking-wider mb-1">Уведомления</p>
      <div
        v-for="n in notifications"
        :key="n.id"
        :class="[
          'p-3 rounded-xl text-xs flex flex-col gap-1',
          n.read ? 'glass-inner' : 'bg-purple-500/15 border border-purple-500/25',
        ]"
      >
        <p :class="n.read ? 'text-white/60' : 'text-white/90'">{{ n.text }}</p>
        <p class="text-white/30">{{ n.time }}</p>
      </div>
    </div>
  </Teleport>
</template>
