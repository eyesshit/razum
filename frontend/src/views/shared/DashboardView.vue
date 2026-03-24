<script setup>
import { ref } from 'vue'

const selectedItem = ref(null)

const openModal = (item) => {
  selectedItem.value = item
}

const closeModal = () => {
  selectedItem.value = null
}

const news = ref([
  {
    id: 1,
    title: 'Открыта регистрация на хакатон по ИИ',
    date: '2025-03-20',
    tag: 'IT',
    content:
      'Регистрация открыта до 24 марта. Участников ждут реальные кейсы, менторы и призовой фонд.',
  },
  {
    id: 2,
    title: 'Добавлены новые мероприятия по медиа',
    date: '2025-03-18',
    tag: 'Медиа',
    content: 'В разделе мероприятий появились новые активности по медиа-направлению.',
  },
])

const announcements = ref([
  {
    id: 1,
    title: 'Технические работы',
    date: '2025-03-22',
    content: 'Платформа будет недоступна с 02:00 до 04:00.',
  },
  {
    id: 2,
    title: 'Обновление системы рейтинга',
    date: '2025-03-19',
    content: 'Изменены коэффициенты сложности мероприятий.',
  },
])

const tags = ref(['IT', 'Медиа', 'Социальные проекты', 'Образование', 'Волонтёрство'])

const stats = ref({
  totalEvents: 124,
  activeUsers: 532,
  todayEvents: 6,
})
</script>

<template>
  <div class="w-full mt-3 grid grid-cols-[1fr_420px] gap-4 flex-1 min-h-0">
    <!-- ЛЕВО -->
    <div class="flex flex-col gap-4 min-h-0 overflow-y-auto">
      <!-- 📊 Статистика -->
      <div class="grid grid-cols-3 gap-4">
        <div class="glass-card p-6 text-center">
          <p class="text-xs text-white/35 mb-2">Всего мероприятий</p>
          <p class="text-2xl text-white">{{ stats.totalEvents }}</p>
        </div>

        <div class="glass-card p-6 text-center">
          <p class="text-xs text-white/35 mb-2">Активных участников</p>
          <p class="text-2xl text-white">{{ stats.activeUsers }}</p>
        </div>

        <div class="glass-card p-6 text-center">
          <p class="text-xs text-white/35 mb-2">Сегодня</p>
          <p class="text-2xl text-purple-400">{{ stats.todayEvents }}</p>
        </div>
      </div>

      <!-- 📰 Новости -->
      <div class="glass-card p-6 flex flex-col gap-4">
        <p class="text-sm text-white/35 uppercase tracking-wider">Новости</p>

        <div class="flex flex-col gap-3">
          <div
            v-for="item in news"
            :key="item.id"
            @click="openModal(item)"
            class="glass-inner p-4 flex justify-between items-center cursor-pointer hover:bg-white/10 transition"
          >
            <div>
              <p class="text-base text-white">{{ item.title }}</p>
              <p class="text-xs text-white/35 mt-1">{{ item.date }}</p>
            </div>

            <span class="glass-pill text-xs">{{ item.tag }}</span>
          </div>
        </div>
      </div>

      <!-- 📢 Объявления -->
      <div class="glass-card p-6 flex flex-col gap-4">
        <p class="text-sm text-white/35 uppercase tracking-wider">Объявления</p>

        <div class="flex flex-col gap-3">
          <div
            v-for="item in announcements"
            :key="item.id"
            @click="openModal(item)"
            class="glass-inner p-4 cursor-pointer hover:bg-white/10 transition"
          >
            <p class="text-base text-white">{{ item.title }}</p>
            <p class="text-xs text-white/35 mt-1">{{ item.date }}</p>
          </div>
        </div>
      </div>

      <!-- 🧭 Направления -->
      <div class="glass-card p-6 flex flex-col gap-4">
        <p class="text-sm text-white/35 uppercase tracking-wider">Популярные направления</p>

        <div class="flex flex-wrap gap-3">
          <span v-for="tag in tags" :key="tag" class="glass-pill text-sm px-4 py-2">
            {{ tag }}
          </span>
        </div>
      </div>
    </div>

    <!-- ПРАВО -->
    <div class="flex flex-col gap-4">
      <!-- 📅 Ближайшие события -->
      <div class="glass-card p-6 flex flex-col gap-4">
        <p class="text-sm text-white/35 uppercase tracking-wider">Ближайшие события</p>

        <div class="flex flex-col gap-3">
          <div class="glass-inner p-4 text-white/70">Хакатон по ИИ — 25 марта</div>
          <div class="glass-inner p-4 text-white/70">Медиафорум — 28 марта</div>
          <div class="glass-inner p-4 text-white/70">Интенсив — 2 апреля</div>
        </div>
      </div>
    </div>

    <!-- 🪟 МОДАЛКА -->
    <div
      v-if="selectedItem"
      class="fixed inset-0 bg-black/60 backdrop-blur-sm flex items-center justify-center z-50"
      @click.self="closeModal"
    >
      <div class="glass-card p-6 w-[500px] max-w-full flex flex-col gap-4">
        <div class="flex justify-between items-start">
          <h2 class="text-lg text-white">{{ selectedItem.title }}</h2>
          <button @click="closeModal" class="text-white/40 hover:text-white">✕</button>
        </div>

        <p class="text-xs text-white/35">{{ selectedItem.date }}</p>

        <p class="text-sm text-white/70 leading-relaxed">
          {{ selectedItem.content }}
        </p>
      </div>
    </div>
  </div>
</template>
