<script setup>
import { computed } from 'vue'
import { Bar } from 'vue-chartjs'
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  BarElement,
  Title,
  Tooltip,
  Legend,
} from 'chart.js'

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend)

const props = defineProps({
  rating: { type: Array, required: true },
})

const chartData = computed(() => ({
  labels: props.rating.slice(0, 8).map((p) => p.username.split(' ')[0]),
  datasets: [
    {
      label: 'Баллы',
      data: props.rating.slice(0, 8).map((p) => p.totalScore),
      backgroundColor: props.rating
        .slice(0, 8)
        .map((_, i) =>
          i === 0
            ? 'rgba(250, 199, 117, 0.9)'
            : i === 1
              ? 'rgba(167, 139, 250, 0.8)'
              : i === 2
                ? 'rgba(196, 181, 253, 0.7)'
                : 'rgba(139, 92, 246, 0.45)',
        ),
      borderRadius: 8,
      borderSkipped: false,
    },
  ],
}))

const options = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { display: false },
    tooltip: {
      backgroundColor: 'rgba(20, 10, 40, 0.95)',
      borderColor: 'rgba(139, 92, 246, 0.3)',
      borderWidth: 1,
      titleColor: 'rgba(255,255,255,0.9)',
      bodyColor: 'rgba(167, 139, 250, 1)',
      padding: 10,
      callbacks: {
        label: (ctx) => `${ctx.parsed.y} баллов`,
      },
    },
  },
  scales: {
    x: {
      grid: { display: false },
      border: { display: false },
      ticks: { color: 'rgba(255,255,255,0.5)', font: { size: 12 } },
    },
    y: {
      grid: { color: 'rgba(255,255,255,0.04)' },
      border: { display: false },
      ticks: { color: 'rgba(255,255,255,0.3)', font: { size: 11 } },
    },
  },
}
</script>

<template>
  <Bar :data="chartData" :options="options" />
</template>
