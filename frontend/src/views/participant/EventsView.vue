<script setup>
import { ref, computed } from 'vue'
import { mockEvents } from '@/mock/events'

const filterDir = ref('all')
const filterStatus = ref('all')
const selectedEvent = ref(null)

const directions = ['IT', 'Социальное проектирование', 'Медиа']

const statusLabels = {
  upcoming: 'Предстоящее',
  active: 'Активное',
  finished: 'Завершённое',
}

const statusColors = {
  upcoming: 'bg-amber-500/20 text-amber-400 border-amber-500/30',
  active: 'bg-emerald-500/20 text-emerald-400 border-emerald-500/30',
  finished: 'bg-white/10 text-white/40 border-white/10',
}

const filteredEvents = computed(() => {
  return mockEvents.filter((e) => {
    if (filterDir.value !== 'all' && e.direction !== filterDir.value) return false
    if (filterStatus.value !== 'all' && e.status !== filterStatus.value) return false
    return true
  })
})

const totalScore = (event) => Math.round(event.baseScore * event.difficultyCoeff)

function selectEvent(event) {
  selectedEvent.value = event
}

function toggleJoin(event) {
  event.joined = !event.joined
}

const showReviewForm = ref(false)

const reviewForm = ref({
  rating: 5,
  text: '',
})

function canLeaveReview(event) {
  return event.status === 'finished' && event.joined && !event.reviewed
}

function openReview() {
  showReviewForm.value = true
}

function submitReview(event) {
  console.log('Отзыв:', reviewForm.value)

  event.reviewed = true
  showReviewForm.value = false

  reviewForm.value = {
    rating: 5,
    text: '',
  }
}
</script>

<template>
  <div class="w-full mt-2 flex flex-col gap-3 min-h-0 flex-1">
    <div class="flex gap-2 flex-wrap items-center">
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

      <div class="w-px h-5 bg-white/10 mx-1"></div>

      <button
        v-for="s in ['all', 'upcoming', 'active', 'finished']"
        :key="s"
        @click="filterStatus = s"
        :class="[
          'border rounded-full px-3 py-1 text-xs transition-colors',
          filterStatus === s
            ? 'bg-purple-500/30 border-purple-500/50 text-purple-300'
            : 'bg-white/5 border-white/15 text-white/50 hover:bg-white/10',
        ]"
      >
        {{ s === 'all' ? 'Все статусы' : statusLabels[s] }}
      </button>
    </div>

    <div class="grid grid-cols-[1fr_340px] gap-3 flex-1 min-h-0">
      <div class="flex flex-col gap-2 overflow-y-auto">
        <div
          v-for="event in filteredEvents"
          :key="event.id"
          @click="selectEvent(event)"
          :class="[
            'bg-white/7 border rounded-xl p-3 cursor-pointer transition-colors flex gap-3',
            selectedEvent?.id === event.id
              ? 'bg-purple-500/15 border-purple-500/40'
              : 'bg-white/5 border-white/10 hover:bg-white/10',
          ]"
        >
          <div
            class="w-14 h-14 rounded-lg bg-purple-500/15 flex items-center justify-center text-2xl"
          >
            🗓
          </div>

          <div class="flex flex-col gap-1 flex-1 min-w-0">
            <div class="flex justify-between items-start gap-2">
              <p class="text-sm font-medium text-white">{{ event.title }}</p>
              <p class="text-sm font-medium text-purple-400 flex-shrink-0">
                +{{ totalScore(event) }}
              </p>
            </div>

            <p class="text-xs text-white/40">
              {{ event.eventDate }} · {{ event.participantsCount }} участников
            </p>

            <div class="flex gap-2 flex-wrap">
              <span
                class="border rounded-full px-2 py-0.5 text-xs bg-purple-500/20 text-purple-300 border-purple-500/30"
              >
                {{ event.direction }}
              </span>

              <span
                :class="['border rounded-full px-2 py-0.5 text-xs', statusColors[event.status]]"
              >
                {{ statusLabels[event.status] }}
              </span>

              <span
                v-if="event.joined"
                class="border rounded-full px-2 py-0.5 text-xs bg-emerald-500/20 text-emerald-400 border-emerald-500/30"
              >
                Записан
              </span>
            </div>
          </div>
        </div>
      </div>

      <div
        class="bg-white/7 border border-white/10 rounded-xl p-4 flex flex-col gap-3 overflow-y-auto"
      >
        <div
          v-if="!selectedEvent"
          class="flex items-center justify-center h-full text-white/20 text-sm"
        >
          Выберите мероприятие
        </div>

        <template v-else>
          <div
            class="w-full h-28 rounded-lg bg-purple-500/15 flex items-center justify-center text-5xl"
          >
            🗓
          </div>

          <div>
            <p class="text-base font-medium text-white">{{ selectedEvent.title }}</p>
            <div class="flex gap-2 mt-2 flex-wrap">
              <span
                class="border rounded-full px-2 py-0.5 text-xs bg-purple-500/20 text-purple-300 border-purple-500/30"
              >
                {{ selectedEvent.direction }}
              </span>

              <span
                :class="[
                  'border rounded-full px-2 py-0.5 text-xs',
                  statusColors[selectedEvent.status],
                ]"
              >
                {{ statusLabels[selectedEvent.status] }}
              </span>
            </div>
          </div>

          <p class="text-xs text-white/50 leading-relaxed">
            {{ selectedEvent.description }}
          </p>

          <div class="flex flex-col gap-2 mt-auto">
            <button
              v-if="selectedEvent.status !== 'finished'"
              @click="toggleJoin(selectedEvent)"
              :class="[
                'w-full rounded-xl py-2 px-4 text-sm transition-colors',
                selectedEvent.joined
                  ? 'bg-emerald-500/25 border border-emerald-500/40 text-emerald-400'
                  : 'bg-purple-600/60 border border-purple-500/50 text-purple-100 hover:bg-purple-600/75',
              ]"
            >
              {{ selectedEvent.joined ? '✓ Вы записаны' : 'Записаться на мероприятие' }}
            </button>

            <template v-else>
              <div class="text-center text-xs text-white/25">Мероприятие завершено</div>

              <button
                v-if="canLeaveReview(selectedEvent)"
                @click="openReview"
                class="w-full bg-purple-600 hover:bg-purple-500 rounded-xl py-2 text-sm text-white"
              >
                Оставить отзыв организатору
              </button>

              <div v-else-if="selectedEvent.reviewed" class="text-center text-xs text-emerald-400">
                ✓ Отзыв отправлен
              </div>
            </template>
          </div>

          <div
            v-if="showReviewForm"
            class="mt-3 bg-white/5 border border-white/10 rounded-xl p-3 flex flex-col gap-2"
          >
            <p class="text-xs text-white/35">Оставить отзыв</p>

            <input
              v-model="reviewForm.rating"
              type="number"
              min="1"
              max="5"
              class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
            />

            <textarea
              v-model="reviewForm.text"
              rows="3"
              class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50 resize-none"
            />

            <div class="flex gap-2">
              <button
                @click="submitReview(selectedEvent)"
                class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
              >
                Отправить
              </button>

              <button
                @click="showReviewForm = false"
                class="bg-white/5 hover:bg-white/10 border border-white/10 rounded-xl px-4 py-2 text-sm text-white/60"
              >
                Отмена
              </button>
            </div>
          </div>
        </template>
      </div>
    </div>
  </div>
</template>
