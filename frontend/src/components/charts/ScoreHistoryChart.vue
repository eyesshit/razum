<script setup>
import { computed } from 'vue'
import { Line } from 'vue-chartjs'
import {
  Chart as ChartJS,
  Title,
  Tooltip,
  Legend,
  LineElement,
  CategoryScale,
  LinearScale,
  PointElement,
  Filler,
  scales,
  plugins,
} from 'chart.js'

ChartJS.register(
  Title,
  Tooltip,
  Legend,
  LineElement,
  CategoryScale,
  LinearScale,
  PointElement,
  Filler,
)

const props = defineProps({
  history: {
    type: Array,
    required: true,
  },
})

const chartData = computed(() => {
  return {
    labels: props.history.map((entry) => entry.date),
    datasets: [
      {
        label: 'Баллы',
        data: props.history.map((entry) => entry.score),
        borderColor: '#a78bfa',
        fill: true,
        tension: 0.4,
        borderWidth: 3,
        pointRadius: 2,
        pointBackgroundColor: '#a78bfa',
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
      text: 'Рост баллов',
      color: 'rgba(255,255,255,0.8)',
      font: { size: 13 },
      padding: { bottom: 12 },
    },
    legend: {
      labels: {
        color: 'rgba(255,255,255,0.5)',
        boxWidth: 12,
        font: { size: 11 },
      },
    },
  },
  scales: {
    x: {
      grid: { color: 'rgba(255,255,255,0.05)' },
      ticks: { color: 'rgba(255,255,255,0.4)', font: { size: 10 } },
      border: { display: false },
    },
    y: {
      beginAtZero: true,
      grid: { color: 'rgba(255,255,255,0.05)' },
      ticks: { color: 'rgba(255,255,255,0.4)', font: { size: 10 } },
      border: { display: false },
    },
  },
  layout: { padding: 10 },
}
</script>
<template>
  <Line :data="chartData" :options="options" />
</template>
