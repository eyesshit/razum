<script setup>
import { ref, computed } from 'vue'
import { mockRating } from '@/mock/rating'
import RatingBarChart from '@/components/charts/RatingBarChart.vue'

const filterDir = ref('all')
const directions = ['IT', 'Социальное проектирование', 'Медиа']

const filtered = computed(() => {
  if (filterDir.value === 'all') return mockRating
  return mockRating.filter((r) => r.direction === filterDir.value)
})

const rankStyle = (rank) => {
  if (rank === 1) return 'text-amber-400 text-lg font-bold'
  if (rank === 2) return 'text-gray-300 text-base font-semibold'
  if (rank === 3) return 'text-amber-600 text-base font-semibold'
  return 'text-white/30 text-sm'
}

const rowStyle = (rank) => {
  if (rank === 1) return 'border-b border-amber-500/20 bg-amber-500/5 hover:bg-amber-500/10'
  if (rank === 2) return 'border-b border-white/8 bg-white/4 hover:bg-white/8'
  if (rank === 3) return 'border-b border-white/6 bg-white/3 hover:bg-white/7'
  return 'border-b border-white/5 hover:bg-white/5'
}
</script>

<template>
  <div class="w-full mt-2 flex flex-col gap-3 flex-1 min-h-0">
    <div class="flex gap-2 flex-wrap">
      <button
        @click="filterDir = 'all'"
        :class="[
          'border rounded-full px-3 py-1 text-xs transition-colors',
          filterDir === 'all'
            ? 'bg-purple-500/30 border-purple-500/50 text-purple-300'
            : 'bg-white/5 border-white/15 text-white/50 hover:bg-white/10',
        ]"
      >
        Все
      </button>
      <button
        v-for="d in directions"
        :key="d"
        @click="filterDir = d"
        :class="[
          'border rounded-full px-3 py-1 text-xs transition-colors',
          filterDir === d
            ? 'bg-purple-500/30 border-purple-500/50 text-purple-300'
            : 'bg-white/5 border-white/15 text-white/50 hover:bg-white/10',
        ]"
      >
        {{ d }}
      </button>
    </div>

    <div class="glass-card p-4" style="height: 200px">
      <RatingBarChart :rating="filtered" />
    </div>

    <div class="glass-card overflow-hidden flex-1 min-h-0 flex flex-col">
      <div class="grid grid-cols-[60px_1fr_160px_100px] gap-4 px-5 py-3 border-b border-white/10">
        <p class="text-xs text-white/25 uppercase tracking-wider">Место</p>
        <p class="text-xs text-white/25 uppercase tracking-wider">Участник</p>
        <p class="text-xs text-white/25 uppercase tracking-wider">Направление</p>
        <p class="text-xs text-white/25 uppercase tracking-wider text-right">Баллы</p>
      </div>

      <div class="overflow-y-auto flex-1">
        <div
          v-for="user in filtered"
          :key="user.userId"
          :class="[
            'grid grid-cols-[60px_1fr_160px_100px] gap-4 px-5 py-3 transition-colors cursor-pointer items-center',
            rowStyle(user.rank),
          ]"
        >
          <div class="flex items-center gap-2">
            <span :class="rankStyle(user.rank)">{{ user.rank }}</span>
            <span v-if="user.rank === 1" class="text-base">🥇</span>
            <span v-else-if="user.rank === 2" class="text-base">🥈</span>
            <span v-else-if="user.rank === 3" class="text-base">🥉</span>
          </div>

          <div class="flex items-center gap-3">
            <div
              :class="[
                'w-8 h-8 rounded-full flex items-center justify-center text-white text-xs flex-shrink-0',
                user.rank === 1
                  ? 'bg-amber-500'
                  : user.rank === 2
                    ? 'bg-gray-500'
                    : user.rank === 3
                      ? 'bg-amber-700'
                      : 'bg-purple-700',
              ]"
            >
              {{ user.username.slice(0, 2) }}
            </div>
            <div>
              <p
                :class="[
                  'font-medium',
                  user.rank <= 3 ? 'text-white text-sm' : 'text-white/80 text-sm',
                ]"
              >
                {{ user.username }}
              </p>
              <p class="text-xs text-white/30">
                {{ user.city }} · {{ user.eventsCount }} мероприятий
              </p>
            </div>
          </div>

          <div class="flex items-center">
            <span
              class="border rounded-full px-2 py-0.5 text-xs bg-purple-500/20 text-purple-300 border-purple-500/30"
            >
              {{ user.direction }}
            </span>
          </div>

          <div class="flex items-center justify-end">
            <span
              :class="[
                'font-medium',
                user.rank === 1 ? 'text-amber-400 text-base' : 'text-purple-400 text-sm',
              ]"
            >
              {{ user.totalScore }}
            </span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
