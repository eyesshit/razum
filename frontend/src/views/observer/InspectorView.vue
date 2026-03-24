<script setup>
import { ref, computed } from 'vue'
import { mockRating } from '@/mock/rating'
import { useRouter } from 'vue-router'
const router = useRouter()

const filterDir = ref('all')
const filterCity = ref('all')
const minEvents = ref(0)
const minScore = ref(0)

const directions = ['IT', 'Социальное проектирование', 'Медиа']

const cities = computed(() => {
  const all = mockRating.map((r) => r.city).filter(Boolean)
  return [...new Set(all)]
})

const candidates = computed(() => {
  return mockRating.filter((r) => {
    if (filterDir.value !== 'all' && r.direction !== filterDir.value) return false
    if (filterCity.value !== 'all' && r.city !== filterCity.value) return false
    if (r.eventsCount < minEvents.value) return false
    if (r.totalScore < minScore.value) return false
    return true
  })
})

const getLevel = (score) => {
  if (score >= 700)
    return { label: 'Резервист', color: 'bg-emerald-500/20 text-emerald-400 border-emerald-500/30' }
  if (score >= 400)
    return { label: 'Претендент', color: 'bg-amber-500/20 text-amber-400 border-amber-500/30' }
  return { label: 'Кандидат', color: 'bg-purple-500/20 text-purple-300 border-purple-500/30' }
}

function downloadPdf(user) {
  alert(`Скачивание PDF для ${user.username}`)
}
function resetFilters() {
  filterDir.value = 'all'
  filterCity.value = 'all'
  minEvents.value = 0
  minScore.value = 0
}
</script>

<template>
  <div class="w-full mt-2 flex flex-col gap-3 flex-1 min-h-0">
    <div class="glass-card p-4 flex flex-wrap gap-4 items-end">
      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Направление</label>
        <select v-model="filterDir" class="glass-input w-auto">
          <option value="all" class="bg-gray-900">Все</option>
          <option v-for="d in directions" :key="d" :value="d" class="bg-gray-900">{{ d }}</option>
        </select>
      </div>
      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Город</label>
        <select v-model="filterCity" class="glass-input w-auto">
          <option value="all" class="bg-gray-900">Все</option>
          <option v-for="c in cities" :key="c" :value="c" class="bg-gray-900">{{ c }}</option>
        </select>
      </div>
      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Мин. мероприятий</label>
        <input
          v-model.number="minEvents"
          type="number"
          min="0"
          placeholder="0"
          class="glass-input w-32"
        />
      </div>
      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Мин. баллов</label>
        <input
          v-model.number="minScore"
          type="number"
          min="0"
          placeholder="0"
          class="glass-input w-32"
        />
      </div>
      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/40 uppercase tracking-wider">Найдено</label>
        <p class="text-white text-sm font-medium py-2">{{ candidates.length }} кандидатов</p>
      </div>
      <button
        @click="resetFilters"
        class="glass-inner rounded-xl px-4 py-2 text-xs text-white/50 hover:bg-white/10 transition-colors"
      >
        Сбросить
      </button>
    </div>

    <div class="glass-card overflow-hidden flex-1 min-h-0 flex flex-col">
      <div
        class="grid grid-cols-[44px_1fr_100px_120px_80px_80px_100px] gap-3 px-4 py-3 border-b border-white/10"
      >
        <p class="text-xs text-white/30 uppercase tracking-wider">#</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Участник</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Город</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Направление</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Ивентов</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Баллы</p>
        <p class="text-xs text-white/30 uppercase tracking-wider">Уровень</p>
      </div>
      <div class="overflow-y-auto flex-1">
        <div
          v-for="user in candidates"
          :key="user.userId"
          @click="router.push('/profile/' + user.userId)"
          class="grid grid-cols-[44px_1fr_100px_120px_80px_80px_100px] gap-3 px-4 py-3 border-b border-white/5 hover:bg-white/5 transition-colors cursor-pointer items-center"
        >
          <p class="text-sm text-white/40">{{ user.rank }}</p>
          <div class="flex items-center gap-2 min-w-0">
            <div
              class="w-7 h-7 rounded-full bg-purple-600 flex items-center justify-center text-white text-xs flex-shrink-0"
            >
              {{ user.username.slice(0, 2) }}
            </div>
            <p class="text-sm text-white truncate">{{ user.username }}</p>
          </div>
          <p class="text-xs text-white/50">{{ user.city }}</p>
          <span
            class="border rounded-full px-2 py-0.5 text-xs bg-purple-500/20 text-purple-300 border-purple-500/30 w-fit"
            >{{ user.direction }}</span
          >
          <p class="text-sm text-white/70">{{ user.eventsCount }}</p>
          <p class="text-sm font-medium text-purple-400">{{ user.totalScore }}</p>
          <span
            :class="[
              'border rounded-full px-2 py-0.5 text-xs w-fit',
              getLevel(user.totalScore).color,
            ]"
            >{{ getLevel(user.totalScore).label }}</span
          >
        </div>
        <div v-if="candidates.length === 0" class="text-center text-white/20 text-sm py-10">
          Кандидатов не найдено
        </div>
      </div>
    </div>
    <p class="text-xs text-white/25 text-center">
      Нажмите на строку чтобы открыть профиль кандидата
    </p>
  </div>
</template>
