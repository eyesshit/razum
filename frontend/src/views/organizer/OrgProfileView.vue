<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()

const events = [
  { id: 1, title: 'IT Форум 2025', participantsCount: 56, status: 'finished', date: '15.03.2025' },
  { id: 2, title: 'Хакатон по ИИ', participantsCount: 34, status: 'active', date: '20.03.2025' },
  {
    id: 3,
    title: 'Конкурс соцпроектов',
    participantsCount: 62,
    status: 'finished',
    date: '17.03.2025',
  },
  { id: 4, title: 'Медиасеминар', participantsCount: 33, status: 'upcoming', date: '25.03.2025' },
  { id: 5, title: 'IT Форум 2024', participantsCount: 56, status: 'finished', date: '15.03.2024' },
  {
    id: 6,
    title: 'Хакатон по ИИ 2',
    participantsCount: 34,
    status: 'finished',
    date: '20.02.2025',
  },
  {
    id: 7,
    title: 'Конкурс соцпроектов 2',
    participantsCount: 62,
    status: 'finished',
    date: '17.01.2025',
  },
  { id: 8, title: 'Медиасеминар 2', participantsCount: 33, status: 'finished', date: '25.12.2024' },
]

const statusColors = {
  finished: 'bg-purple-500/20 text-purple-400 border-purple-500/30',
  active: 'bg-emerald-500/20 text-emerald-400 border-emerald-500/30',
  upcoming: 'bg-amber-500/20 text-amber-400 border-amber-500/30',
}

const statusLabels = { finished: 'Завершено', active: 'Активно', upcoming: 'Скоро' }

const reviews = [
  {
    id: 1,
    author: 'Иван Петров',
    rating: 5,
    event: 'IT Форум 2025',
    text: 'Отличная организация, всё чётко и по делу',
  },
  {
    id: 2,
    author: 'Мария Сидорова',
    rating: 4,
    event: 'Хакатон по ИИ',
    text: 'Хороший формат, призы реально крутые',
  },
  {
    id: 3,
    author: 'Алексей Новиков',
    rating: 5,
    event: 'Конкурс соцпроектов',
    text: 'Организатор всегда на связи, рекомендую',
  },
  {
    id: 4,
    author: 'Анна Козлова',
    rating: 4,
    event: 'Медиасеминар',
    text: 'Всё понравилось, жду следующих мероприятий',
  },
  {
    id: 5,
    author: 'Дмитрий Волков',
    rating: 5,
    event: 'IT Форум 2025',
    text: 'Очень полезно, много новых знакомств',
  },
  {
    id: 6,
    author: 'Екатерина Лебедева',
    rating: 3,
    event: 'Хакатон по ИИ',
    text: 'Неплохо, но можно было лучше организовать',
  },
]
</script>

<template>
  <div class="grid grid-cols-[1fr_2fr] gap-3 w-full mt-2 flex-1 min-h-0">
    <div class="glass-card flex flex-col gap-4 items-center p-4">
      <div
        class="w-20 h-20 rounded-full bg-gradient-to-br from-purple-600 to-indigo-600 flex items-center justify-center text-white text-2xl font-medium"
      >
        СА
      </div>
      <div class="text-center">
        <h2 class="text-white text-lg font-medium">Смирнов Алексей</h2>
        <p class="text-white/40 text-sm">Организатор</p>
      </div>

      <div class="flex gap-2 w-full">
        <div class="glass-inner flex-1 text-center p-3">
          <p class="text-2xl font-medium text-white">12</p>
          <p class="text-xs text-white/40">мероприятий</p>
        </div>
        <div class="glass-inner flex-1 text-center p-3">
          <p class="text-2xl font-medium text-purple-400">4.8</p>
          <p class="text-xs text-white/40">рейтинг</p>
        </div>
      </div>

      <div class="flex flex-col gap-2 w-full">
        <p class="text-xs text-white/40 uppercase tracking-wider">Типичные призы</p>
        <div class="flex flex-wrap gap-2">
          <span class="glass-pill">Форумы</span>
          <span class="glass-pill">Мерч</span>
          <span class="glass-pill">Стажировки</span>
          <span class="glass-pill">Встречи</span>
        </div>
      </div>

      <button
        @click="router.push('/organizer/create')"
        class="w-full bg-purple-600 hover:bg-purple-500 transition-colors rounded-xl py-2 px-3 text-white text-sm font-medium mt-auto"
      >
        Создать мероприятие
      </button>
    </div>

    <div class="flex flex-col gap-3 min-h-0">
      <div class="glass-card flex flex-col gap-3 p-4 flex-1 min-h-0">
        <p class="text-xs text-white/40 uppercase tracking-wider">Проведённые мероприятия</p>
        <div class="overflow-y-auto flex-1">
          <table class="w-full">
            <thead>
              <tr>
                <th class="text-xs text-white/25 font-normal text-left pb-2">Название</th>
                <th class="text-xs text-white/25 font-normal text-left pb-2">Участников</th>
                <th class="text-xs text-white/25 font-normal text-left pb-2">Статус</th>
                <th class="text-xs text-white/25 font-normal text-left pb-2">Дата</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="event in events"
                :key="event.id"
                class="border-t border-white/5 cursor-pointer hover:bg-white/5 transition-colors"
                @click="router.push('/events/' + event.id)"
              >
                <td class="text-sm text-white/80 py-2 pr-4">{{ event.title }}</td>
                <td class="text-sm text-white/80 py-2 pr-4">{{ event.participantsCount }}</td>
                <td class="py-2 pr-4">
                  <span
                    :class="['border rounded-full px-2 py-0.5 text-xs', statusColors[event.status]]"
                  >
                    {{ statusLabels[event.status] }}
                  </span>
                </td>
                <td class="text-sm text-white/40 py-2">{{ event.date }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <div class="glass-card flex flex-col gap-3 p-4">
        <p class="text-xs text-white/40 uppercase tracking-wider">Отзывы участников</p>
        <div class="overflow-y-auto max-h-44">
          <div class="grid grid-cols-3 gap-2">
            <div
              v-for="review in reviews"
              :key="review.id"
              class="glass-inner rounded-xl p-3 flex flex-col gap-1"
            >
              <div class="flex justify-between items-center">
                <p class="text-xs text-white/70 font-medium">{{ review.author }}</p>
                <p class="text-xs text-amber-400">
                  {{ '★'.repeat(review.rating) }}{{ '☆'.repeat(5 - review.rating) }}
                </p>
              </div>
              <p class="text-xs text-white/30">{{ review.event }}</p>
              <p class="text-xs text-white/55 leading-relaxed">{{ review.text }}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
