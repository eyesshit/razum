<script setup>
import { ref, computed } from 'vue'

const activeTab = ref('events')

// ===================== DATA =====================

const pendingEvents = ref([
  {
    id: 1,
    title: 'Хакатон по ИИ',
    date: '2025-03-25',
    direction: 'IT',
    baseScore: 50,
    difficultyCoeff: 1.5,
  },
])

const reviews = ref([
  { id: 1, author: 'Иван', rating: 5, text: 'Отлично!' },
  { id: 2, author: 'Мария', rating: 2, text: 'Слабая организация' },
])

const editingEvent = ref(null)
const editingReview = ref(null)

const creatingType = ref(null)
const contentForm = ref({
  title: '',
  content: '',
})

// ===================== EVENTS =====================

const approve = (id) => {
  pendingEvents.value = pendingEvents.value.filter((e) => e.id !== id)
}

const reject = (id) => {
  pendingEvents.value = pendingEvents.value.filter((e) => e.id !== id)
}

const openEditEvent = (event) => {
  editingEvent.value = { ...event }
}

const totalScore = computed(() => {
  if (!editingEvent.value) return 0
  return Math.round(editingEvent.value.baseScore * editingEvent.value.difficultyCoeff)
})

const saveEvent = () => {
  const i = pendingEvents.value.findIndex((e) => e.id === editingEvent.value.id)
  if (i !== -1) pendingEvents.value[i] = editingEvent.value
  editingEvent.value = null
}

// ===================== REVIEWS =====================

const openEditReview = (review) => {
  editingReview.value = { ...review }
}

const saveReview = () => {
  const i = reviews.value.findIndex((r) => r.id === editingReview.value.id)
  if (i !== -1) reviews.value[i] = editingReview.value
  editingReview.value = null
}

// ===================== CONTENT =====================

const openCreate = (type) => {
  creatingType.value = type
  contentForm.value = { title: '', content: '' }
}

const saveContent = () => {
  console.log(creatingType.value, contentForm.value)
  creatingType.value = null
}
</script>

<template>
  <div class="w-full mt-2 flex flex-col gap-3">
    <!-- ТАБЫ -->
    <div class="glass-card p-2 flex gap-2 w-fit">
      <button
        @click="activeTab = 'events'"
        class="px-4 py-1 rounded-lg text-sm"
        :class="
          activeTab === 'events' ? 'bg-purple-600 text-white' : 'text-white/40 hover:text-white'
        "
      >
        Мероприятия
      </button>

      <button
        @click="activeTab = 'reviews'"
        class="px-4 py-1 rounded-lg text-sm"
        :class="
          activeTab === 'reviews' ? 'bg-purple-600 text-white' : 'text-white/40 hover:text-white'
        "
      >
        Отзывы
      </button>

      <button
        @click="activeTab = 'content'"
        class="px-4 py-1 rounded-lg text-sm"
        :class="
          activeTab === 'content' ? 'bg-purple-600 text-white' : 'text-white/40 hover:text-white'
        "
      >
        Контент
      </button>
    </div>

    <!-- ================= EVENTS ================= -->
    <div v-if="activeTab === 'events'" class="flex flex-col gap-3">
      <div class="glass-card p-4 flex flex-col gap-3">
        <p class="text-xs text-white/40 uppercase tracking-wider">На проверке</p>

        <div
          v-for="event in pendingEvents"
          :key="event.id"
          class="glass-inner p-4 flex justify-between items-center"
        >
          <div>
            <p class="text-white text-sm">{{ event.title }}</p>
            <p class="text-xs text-white/40">{{ event.date }} • {{ event.direction }}</p>
          </div>

          <div class="flex gap-2">
            <button
              @click="openEditEvent(event)"
              class="px-3 py-1 text-xs bg-white/10 border border-white/20 text-white/60 rounded-xl hover:bg-white/20"
            >
              Редактировать
            </button>

            <button
              @click="approve(event.id)"
              class="px-3 py-1 text-xs bg-emerald-500/20 border border-emerald-500/30 text-emerald-400 rounded-xl"
            >
              Одобрить
            </button>

            <button
              @click="reject(event.id)"
              class="px-3 py-1 text-xs bg-red-500/20 border border-red-500/30 text-red-400 rounded-xl"
            >
              Отклонить
            </button>
          </div>
        </div>

        <div v-if="!pendingEvents.length" class="text-white/30 text-sm text-center py-3">
          Нет заявок
        </div>
      </div>

      <!-- РЕДАКТИРОВАНИЕ -->
      <div v-if="editingEvent" class="glass-card p-5 flex flex-col gap-4">
        <p class="text-xs text-white/40 uppercase tracking-wider">Редактирование мероприятия</p>

        <div class="grid grid-cols-2 gap-3">
          <input
            v-model="editingEvent.date"
            type="date"
            class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          />

          <input
            v-model="editingEvent.direction"
            class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          />

          <input
            v-model="editingEvent.baseScore"
            type="number"
            class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          />

          <input
            v-model="editingEvent.difficultyCoeff"
            type="number"
            step="0.1"
            class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          />
        </div>

        <div class="glass-inner p-3 flex justify-between">
          <span class="text-white/40 text-xs">Итоговые баллы</span>
          <span class="text-purple-400 text-lg">+{{ totalScore }}</span>
        </div>

        <div class="flex gap-2">
          <button
            @click="saveEvent"
            class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
          >
            Сохранить
          </button>

          <button
            @click="editingEvent = null"
            class="bg-white/5 hover:bg-white/10 border border-white/10 rounded-xl px-4 py-2 text-sm text-white/60"
          >
            Отмена
          </button>
        </div>
      </div>
    </div>

    <!-- ================= REVIEWS ================= -->
    <div v-if="activeTab === 'reviews'" class="flex flex-col gap-3">
      <div class="glass-card p-4 flex flex-col gap-3">
        <p class="text-xs text-white/40 uppercase tracking-wider">Отзывы</p>

        <div class="grid grid-cols-2 gap-3">
          <div
            v-for="review in reviews"
            :key="review.id"
            class="glass-inner p-3 flex flex-col gap-2"
          >
            <div class="flex justify-between">
              <p class="text-xs text-white">{{ review.author }}</p>
              <p class="text-xs text-amber-400">
                {{ '★'.repeat(review.rating) }}
              </p>
            </div>

            <p class="text-xs text-white/60">{{ review.text }}</p>

            <button
              @click="openEditReview(review)"
              class="text-xs text-purple-400 hover:text-purple-300"
            >
              редактировать
            </button>
          </div>
        </div>
      </div>

      <!-- РЕДАКТИРОВАНИЕ ОТЗЫВА -->
      <div v-if="editingReview" class="glass-card p-5 flex flex-col gap-4">
        <input
          v-model="editingReview.rating"
          type="number"
          min="1"
          max="5"
          class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
        />

        <textarea
          v-model="editingReview.text"
          class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
        />

        <div class="flex gap-2">
          <button
            @click="saveReview"
            class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
          >
            Сохранить
          </button>

          <button
            @click="editingReview = null"
            class="bg-white/5 hover:bg-white/10 border border-white/10 rounded-xl px-4 py-2 text-sm text-white/60"
          >
            Отмена
          </button>
        </div>
      </div>
    </div>

    <!-- ================= CONTENT ================= -->
    <div v-if="activeTab === 'content'" class="flex flex-col gap-3">
      <div class="glass-card p-4 flex gap-2">
        <button
          @click="openCreate('news')"
          class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
        >
          + Новость
        </button>

        <button
          @click="openCreate('announcement')"
          class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
        >
          + Объявление
        </button>
      </div>

      <div v-if="creatingType" class="glass-card p-5 flex flex-col gap-4">
        <input
          v-model="contentForm.title"
          class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
        />

        <textarea
          v-model="contentForm.content"
          class="bg-white/10 border border-white/10 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
        />

        <div class="flex gap-2">
          <button
            @click="saveContent"
            class="bg-purple-600 hover:bg-purple-500 rounded-xl px-4 py-2 text-sm text-white"
          >
            Опубликовать
          </button>

          <button
            @click="creatingType = null"
            class="bg-white/5 hover:bg-white/10 border border-white/10 rounded-xl px-4 py-2 text-sm text-white/60"
          >
            Отмена
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
