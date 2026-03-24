<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const form = ref({
  title: '',
  description: '',
  date: '',
  direction: '',
  baseScore: null,
  difficultyCoeff: 1.0,
  bonuses: [],
})

const bonusInput = ref('')

const directions = ['IT', 'Социальное проектирование', 'Медиа']

const totalScore = computed(() => {
  if (!form.value.baseScore || !form.value.difficultyCoeff) return 0
  return Math.round(form.value.baseScore * form.value.difficultyCoeff)
})

function addBonus() {
  const val = bonusInput.value.trim()
  if (val && !form.value.bonuses.includes(val)) {
    form.value.bonuses.push(val)
  }
  bonusInput.value = ''
}

function removeBonus(index) {
  form.value.bonuses.splice(index, 1)
}

function handleSubmit() {
  console.log(form.value)
  router.push('/organizer/dashboard')
}
</script>

<template>
  <div class="w-full mt-2 grid grid-cols-[1fr_1fr] grid-rows-[1fr_1fr] gap-3">
    <div class="bg-white/20 border border-white/20 rounded-xl shadow-lg p-6 flex flex-col gap-4">
      <p class="text-white text-lg font-medium">Новое мероприятие</p>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/50 uppercase tracking-wider">Название</label>
        <input
          v-model="form.title"
          type="text"
          placeholder="Введите название"
          class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm placeholder-white/30 outline-none focus:border-purple-500/50"
        />
      </div>

      <div class="flex flex-col gap-1">
        <label class="text-xs text-white/50 uppercase tracking-wider">Описание</label>
        <textarea
          v-model="form.description"
          placeholder="Введите описание"
          rows="3"
          class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm placeholder-white/30 outline-none focus:border-purple-500/50 resize-none"
        />
      </div>

      <div class="grid grid-cols-2 gap-3">
        <div class="flex flex-col gap-1">
          <label class="text-xs text-white/50 uppercase tracking-wider">Дата</label>
          <input
            v-model="form.date"
            type="date"
            class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          />
        </div>

        <div class="flex flex-col gap-1">
          <label class="text-xs text-white/50 uppercase tracking-wider">Направление</label>
          <select
            v-model="form.direction"
            class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm outline-none focus:border-purple-500/50"
          >
            <option value="" disabled class="bg-gray-900">Выберите</option>
            <option v-for="d in directions" :key="d" :value="d" class="bg-gray-900">{{ d }}</option>
          </select>
        </div>
      </div>

      <div class="grid grid-cols-2 gap-3">
        <div class="flex flex-col gap-1">
          <label class="text-xs text-white/50 uppercase tracking-wider">Базовые баллы</label>
          <input
            v-model="form.baseScore"
            type="number"
            placeholder="50"
            min="1"
            class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm placeholder-white/30 outline-none focus:border-purple-500/50"
          />
        </div>

        <div class="flex flex-col gap-1">
          <label class="text-xs text-white/50 uppercase tracking-wider">Коэфф. сложности</label>
          <input
            v-model="form.difficultyCoeff"
            type="number"
            placeholder="1.0"
            min="0.5"
            max="3.0"
            step="0.1"
            class="bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm placeholder-white/30 outline-none focus:border-purple-500/50"
          />
        </div>
      </div>

      <div class="flex flex-col gap-2">
        <label class="text-xs text-white/50 uppercase tracking-wider">Бонусы</label>
        <div class="flex gap-2">
          <input
            v-model="bonusInput"
            type="text"
            placeholder="Мерч, билеты, встречи..."
            class="flex-1 bg-white/10 border border-white/20 rounded-xl px-3 py-2 text-white text-sm placeholder-white/30 outline-none focus:border-purple-500/50"
            @keyup.enter="addBonus"
          />
          <button
            @click="addBonus"
            class="bg-purple-500/30 border border-purple-500/40 rounded-xl px-4 py-2 text-purple-300 text-sm hover:bg-purple-500/40 transition-colors"
          >
            + Добавить
          </button>
        </div>
        <div class="flex flex-wrap gap-2" v-if="form.bonuses.length">
          <div
            v-for="(bonus, index) in form.bonuses"
            :key="index"
            class="bg-purple-500/20 border border-purple-500/30 rounded-full px-3 py-1 text-xs text-purple-300 flex items-center gap-2"
          >
            {{ bonus }}
            <span
              @click="removeBonus(index)"
              class="cursor-pointer text-purple-400 hover:text-white transition-colors"
              >✕</span
            >
          </div>
        </div>
      </div>

      <button
        @click="handleSubmit"
        class="w-full bg-purple-600 hover:bg-purple-500 transition-colors rounded-xl py-2 px-4 text-white text-sm font-medium mt-2"
      >
        Создать мероприятие
      </button>
    </div>

    <div class="flex flex-col gap-3">
      <div class="bg-white/20 border border-white/20 rounded-xl shadow-lg p-6 flex flex-col gap-4">
        <p class="text-xs text-white/50 uppercase tracking-wider">Превью карточки</p>

        <div class="bg-white/10 border border-white/10 rounded-xl p-4 flex flex-col gap-3">
          <div class="flex justify-between items-start">
            <p class="text-white font-medium text-base">
              {{ form.title || 'Название мероприятия' }}
            </p>
            <span
              v-if="form.direction"
              class="bg-purple-500/20 border border-purple-500/30 rounded-full px-2 py-0.5 text-xs text-purple-300"
              >{{ form.direction }}</span
            >
          </div>

          <p class="text-xs text-white/50 leading-relaxed">
            {{ form.description || 'Описание мероприятия появится здесь...' }}
          </p>

          <div class="flex items-center gap-3 text-xs text-white/40">
            <span v-if="form.date">📅 {{ form.date }}</span>
            <span v-else>📅 Дата не указана</span>
          </div>

          <div class="border-t border-white/10 pt-3 flex items-center justify-between">
            <div class="flex flex-col gap-1">
              <p class="text-xs text-white/40">Итоговые баллы</p>
              <p class="text-xl font-medium text-purple-400">+{{ totalScore }}</p>
            </div>
            <div class="flex flex-col gap-1 text-right">
              <p class="text-xs text-white/40">Коэфф. сложности</p>
              <p class="text-sm text-white/70">× {{ form.difficultyCoeff }}</p>
            </div>
          </div>

          <div class="flex flex-wrap gap-2" v-if="form.bonuses.length">
            <p class="text-xs text-white/40 w-full">Бонусы</p>
            <div
              v-for="(bonus, index) in form.bonuses"
              :key="index"
              class="bg-white/10 border border-white/10 rounded-full px-3 py-1 text-xs text-white/60"
            >
              {{ bonus }}
            </div>
          </div>
        </div>

        <div class="bg-white/5 border border-white/10 rounded-xl p-3">
          <p class="text-xs text-white/30 mb-2">Подсказка</p>
          <p class="text-xs text-white/50 leading-relaxed">
            Итоговые баллы считаются как базовые баллы × коэффициент сложности. Чем сложнее
            мероприятие — тем выше коэффициент.
          </p>
        </div>
      </div>
    </div>
  </div>
</template>
