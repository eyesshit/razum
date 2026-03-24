<script setup>
import { useRoute, useRouter } from 'vue-router'
import { computed, ref } from 'vue'
import { mockEvents } from '@/mock/events'

const route = useRoute()
const router = useRouter()

const event = computed(() => mockEvents.find((e) => e.id === Number(route.params.id)))
const joined = ref(event.value?.joined || false)
const totalScore = computed(() =>
  event.value ? Math.round(event.value.baseScore * event.value.difficultyCoeff) : 0,
)

const statusLabels = { upcoming: 'Предстоящее', active: 'Активное', finished: 'Завершённое' }
const statusColors = {
  upcoming: 'bg-amber-500/20 text-amber-400 border-amber-500/30',
  active: 'bg-emerald-500/20 text-emerald-400 border-emerald-500/30',
  finished: 'bg-white/10 text-white/40 border-white/10',
}
</script>

<template>
  <div v-if="event" class="w-full mt-2 grid grid-cols-[1fr_360px] gap-3 flex-1 min-h-0">
    <div class="flex flex-col gap-3 min-h-0 overflow-y-auto">
      <button
        @click="router.back()"
        class="flex items-center gap-2 text-white/40 hover:text-white/70 text-sm transition-colors w-fit"
      >
        ← Назад
      </button>

      <div class="glass-card p-6 flex flex-col gap-4">
        <div class="flex justify-between items-start gap-4">
          <h1 class="text-white text-xl font-medium">{{ event.title }}</h1>
          <div class="flex gap-2 flex-shrink-0">
            <span
              class="border rounded-full px-3 py-1 text-xs bg-purple-500/20 text-purple-300 border-purple-500/30"
              >{{ event.direction }}</span
            >
            <span :class="['border rounded-full px-3 py-1 text-xs', statusColors[event.status]]">{{
              statusLabels[event.status]
            }}</span>
          </div>
        </div>

        <p class="text-white/60 text-sm leading-relaxed">{{ event.description }}</p>

        <div class="grid grid-cols-3 gap-3">
          <div class="glass-inner p-3 text-center">
            <p class="text-xs text-white/35 mb-1">Дата</p>
            <p class="text-sm text-white">{{ event.eventDate }}</p>
          </div>
          <div class="glass-inner p-3 text-center">
            <p class="text-xs text-white/35 mb-1">Участников</p>
            <p class="text-sm text-white">{{ event.participantsCount }}</p>
          </div>
          <div class="glass-inner p-3 text-center">
            <p class="text-xs text-white/35 mb-1">Итого баллов</p>
            <p class="text-base font-medium text-purple-400">+{{ totalScore }}</p>
          </div>
        </div>

        <div class="flex flex-col gap-2 border-t border-white/10 pt-4">
          <p class="text-xs text-white/35 uppercase tracking-wider">Начисление баллов</p>
          <div class="flex items-center gap-3 text-sm text-white/70">
            <span>{{ event.baseScore }} базовых</span>
            <span class="text-white/30">×</span>
            <span>{{ event.difficultyCoeff }} сложность</span>
            <span class="text-white/30">=</span>
            <span class="text-purple-400 font-medium">{{ totalScore }} баллов</span>
          </div>
        </div>

        <div v-if="event.bonuses?.length" class="flex flex-col gap-2 border-t border-white/10 pt-4">
          <p class="text-xs text-white/35 uppercase tracking-wider">Бонусы за участие</p>
          <div class="flex flex-wrap gap-2">
            <span v-for="bonus in event.bonuses" :key="bonus" class="glass-pill">{{ bonus }}</span>
          </div>
        </div>
      </div>
    </div>

    <div class="flex flex-col gap-3">
      <div class="glass-card p-4 flex flex-col gap-4">
        <p class="text-xs text-white/35 uppercase tracking-wider">Организатор</p>
        <div class="flex items-center gap-3">
          <div
            class="w-10 h-10 rounded-full bg-purple-600 flex items-center justify-center text-white text-sm flex-shrink-0"
          >
            {{ event.organizer.username?.slice(0, 2) || 'ОР' }}
          </div>
          <div>
            <p class="text-sm text-white">{{ event.organizer.username }}</p>
            <p class="text-xs text-white/35">
              Рейтинг доверия: {{ event.organizer.trustRating }}/5
            </p>
          </div>
        </div>
        <div class="text-amber-400 text-sm">
          {{ '★'.repeat(Math.round(event.organizer.trustRating))
          }}{{ '☆'.repeat(5 - Math.round(event.organizer.trustRating)) }}
        </div>
        <button
          @click="router.push('/organizer/' + event.organizer.id)"
          class="w-full glass-inner rounded-xl py-2 text-xs text-white/50 hover:bg-white/10 transition-colors"
        >
          Профиль организатора →
        </button>
      </div>

      <div class="glass-card p-4 flex flex-col gap-3">
        <div class="flex justify-between text-xs text-white/35">
          <span>Записалось участников</span>
          <span>{{ event.participantsCount }}</span>
        </div>
        <div class="h-1.5 bg-white/10 rounded-full overflow-hidden">
          <div class="h-full bg-purple-500 rounded-full" style="width: 60%"></div>
        </div>
        <button
          v-if="event.status !== 'finished'"
          @click="joined = !joined"
          :class="[
            'w-full rounded-xl py-3 text-sm font-medium transition-colors mt-2',
            joined
              ? 'bg-emerald-500/25 border border-emerald-500/40 text-emerald-400'
              : 'bg-purple-600 hover:bg-purple-500 text-white',
          ]"
        >
          {{ joined ? '✓ Вы записаны' : 'Записаться на мероприятие' }}
        </button>
        <div v-else class="text-center text-xs text-white/25 py-2">Мероприятие завершено</div>
      </div>
    </div>
  </div>

  <div v-else class="flex-1 flex items-center justify-center text-white/20 text-sm">
    Мероприятие не найдено
  </div>
</template>
