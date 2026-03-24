<script setup>
import { mockUser } from '@/mock/user'
import ScoreHistoryChart from '@/components/charts/ScoreHistoryChart.vue'
import DirectionPieChart from '@/components/charts/DirectionPieChart.vue'

const directionColors = {
  IT: 'bg-purple-500',
  'Социальное проектирование': 'bg-emerald-600',
  Медиа: 'bg-amber-600',
}

const currentScore = 340
const targetScore = 500
const progressPercent = Math.round((currentScore / targetScore) * 100)
</script>

<template>
  <div class="flex flex-col gap-3 mt-2 w-full flex-1 min-h-0">
    <div class="grid grid-cols-[1fr_2fr] gap-3">
      <div class="glass-card flex flex-col gap-3 items-center p-4">
        <div
          class="w-20 h-20 rounded-full bg-gradient-to-br from-purple-600 to-indigo-600 flex items-center justify-center text-white text-2xl font-medium"
        >
          ИИ
        </div>
        <div class="text-center">
          <p class="text-white text-lg font-medium">{{ mockUser.username }}</p>
          <p class="text-white/40 text-sm">{{ mockUser.city }} · {{ mockUser.direction }}</p>
        </div>
        <span
          class="border border-purple-500/40 bg-purple-500/20 rounded-full px-3 py-1 text-xs text-purple-300"
        >
          Кандидат
        </span>
        <div class="flex gap-2 w-full">
          <div class="glass-inner flex-1 text-center p-3">
            <p class="text-lg font-medium text-white">{{ mockUser.totalScore }}</p>
            <p class="text-xs text-white/40">баллов</p>
          </div>
          <div class="glass-inner flex-1 text-center p-3">
            <p class="text-lg font-medium text-white">#{{ mockUser.rank }}</p>
            <p class="text-xs text-white/40">место</p>
          </div>
          <div class="glass-inner flex-1 text-center p-3">
            <p class="text-lg font-medium text-white">{{ mockUser.eventsCount }}</p>
            <p class="text-xs text-white/40">ивентов</p>
          </div>
        </div>
      </div>

      <div class="glass-card flex flex-col gap-4 p-4">
        <div class="flex justify-between items-start">
          <div>
            <p class="text-white/40 text-xs uppercase tracking-wider">Текущий уровень</p>
            <p class="text-white text-xl font-medium mt-1">Кандидат</p>
          </div>
          <div class="text-right">
            <p class="text-white/40 text-xs uppercase tracking-wider">Следующий уровень</p>
            <p class="text-purple-400 text-xl font-medium mt-1">Резервист</p>
          </div>
        </div>

        <div class="flex flex-col gap-2">
          <div class="h-2 rounded-full bg-white/10 overflow-hidden">
            <div
              class="h-full rounded-full bg-gradient-to-r from-purple-700 to-purple-400 transition-all"
              :style="{ width: progressPercent + '%' }"
            ></div>
          </div>
          <div class="flex justify-between text-xs text-white/35">
            <span>{{ currentScore }} баллов</span>
            <span>осталось {{ targetScore - currentScore }}</span>
            <span>{{ targetScore }}</span>
          </div>
        </div>

        <div class="flex gap-2 flex-wrap">
          <span class="glass-pill">До резервиста: <span class="text-white">160 баллов</span></span>
          <span class="glass-pill">~ <span class="text-white">3 мероприятия</span></span>
          <span class="glass-pill">Прогноз: <span class="text-white">апрель 2025</span></span>
        </div>
      </div>
    </div>

    <div class="grid grid-cols-3 gap-3 flex-1 min-h-0">
      <div class="glass-card p-4 flex flex-col min-h-0">
        <p class="text-xs text-white/40 uppercase tracking-wider mb-3">Рост баллов</p>
        <div class="flex-1 min-h-0">
          <ScoreHistoryChart :history="mockUser.scoreHistory" />
        </div>
      </div>

      <div class="glass-card p-4 flex flex-col min-h-0">
        <p class="text-xs text-white/40 uppercase tracking-wider mb-3">По направлениям</p>
        <div class="flex-1 min-h-0">
          <DirectionPieChart :participations="mockUser.participations" />
        </div>
      </div>

      <div class="glass-card p-4 flex flex-col gap-2 overflow-y-auto">
        <p class="text-xs text-white/40 uppercase tracking-wider">Портфолио</p>
        <div
          v-for="item in mockUser.participations"
          :key="item.eventId"
          class="flex items-center gap-3 p-2 rounded-lg bg-white/5 border border-white/8"
        >
          <div
            :class="['w-2 h-2 rounded-full flex-shrink-0', directionColors[item.direction]]"
          ></div>
          <div class="flex flex-col flex-1 min-w-0">
            <p class="text-xs text-white/80 truncate">{{ item.eventTitle }}</p>
            <p class="text-xs text-white/35">{{ item.date }} · {{ item.direction }}</p>
          </div>
          <p class="text-sm font-medium text-purple-400 flex-shrink-0">+{{ item.scoreAwarded }}</p>
        </div>
      </div>
    </div>
  </div>
</template>
