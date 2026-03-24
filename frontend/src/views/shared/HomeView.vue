<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()
const stats = [
  { label: 'Всего участников', value: '1234' },
  { label: 'Проведено мероприятий', value: '86' },
  { label: 'Организаторов', value: '42' },
]

const roles = [
  { title: 'Участник', desc: 'Участвуй в ивентах, копи баллы и попадай в топ' },
  { title: 'Организатор', desc: 'Создавай мероприятия, раздавай мерч и находи таланты' },
  { title: 'Кадровая служба', desc: 'Анализируй активность и отбирай лучших для госслужбы' },
]
</script>

<template>
  <div class="flex-1 flex flex-col items-center justify-center gap-8">
    <div class="text-center flex flex-col gap-2">
      <h1 class="text-white text-3xl font-medium">РАЗУМ 2.0: Твой социальный лифт</h1>
      <p class="text-white/40 text-sm">Платформа рейтинга активности молодёжного парламента</p>
    </div>

    <div class="flex gap-4">
      <div
        v-for="stat in stats"
        :key="stat.label"
        class="glass-card px-6 py-4 text-center min-w-36"
      >
        <p class="text-xs text-white/40 mb-1">{{ stat.label }}</p>
        <p class="text-2xl font-medium text-white">{{ stat.value }}</p>
      </div>
    </div>

    <button
      class="bg-purple-600 hover:bg-purple-500 transition-colors text-white rounded-xl px-8 py-3 text-sm font-medium"
      @click="router.push('/register')"
    >
      Присоединиться!
    </button>

    <div class="flex gap-4 w-full max-w-2xl">
      <div
        v-for="role in roles"
        :key="role.title"
        class="glass-card flex-1 p-4 flex flex-col gap-2 border-purple-500/20"
      >
        <p class="text-sm font-medium text-white">{{ role.title }}</p>
        <p class="text-xs text-white/50 leading-relaxed">{{ role.desc }}</p>
      </div>
    </div>
  </div>
</template>
