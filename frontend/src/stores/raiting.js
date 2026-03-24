import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { mockRating } from '@/mock/rating'

export const useRatingStore = defineStore('rating', () => {
  const rating = ref([...mockRating])
  const filterDir = ref('all')

  const directions = ['IT', 'Социальное проектирование', 'Медиа']

  const filteredRating = computed(() => {
    if (filterDir.value === 'all') return rating.value
    return rating.value.filter((r) => r.direction === filterDir.value)
  })

  return {
    rating,
    filterDir,
    directions,
    filteredRating,
  }
})
