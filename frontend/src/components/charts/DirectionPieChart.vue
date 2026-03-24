<script setup>
import { computed } from 'vue'
import { Pie } from 'vue-chartjs'
import { Chart as ChartJS, Title, Tooltip, Legend, ArcElement } from 'chart.js'

ChartJS.register(Title, Tooltip, Legend, ArcElement)

const props = defineProps({
  participations: {
    type: Array,
    required: true,
  },
})

const chartData = computed(() => {
  const counts = {}
  props.participations.forEach((participation) => {
    counts[participation.direction] =
      (counts[participation.direction] || 0) + participation.scoreAwarded
  })
  return {
    labels: Object.keys(counts),
    datasets: [
      {
        label: 'Направления',
        data: Object.values(counts),
        backgroundColor: ['#7c3aed', '#0f6e56', '#854f0b'],
        borderWidth: 0,
      },
    ],
  }
})

const options = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    title: {
      display: true,
      text: 'По направлениям',
      color: 'rgba(255,255,255,0.8)',
      font: { size: 13 },
      padding: { bottom: 12 },
    },
    legend: {
      position: 'bottom',
      labels: {
        color: 'rgba(255,255,255,0.5)',
        boxWidth: 12,
        font: { size: 11 },
        padding: 12,
      },
    },
  },
  layout: { padding: { top: 0, bottom: 0, left: 20, right: 20 } },
}
</script>
<template>
  <div class="flex items-center justify-center h-full">
    <Pie :data="chartData" :options="options" />
  </div>
</template>
