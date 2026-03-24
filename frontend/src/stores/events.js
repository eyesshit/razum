import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { mockEvents } from '@/mock/events'

export const useEventsStore = defineStore('events', () => {
  const events = ref([...mockEvents])
  const selectedEvent = ref(null)

  const getEventById = (id) => events.value.find((e) => e.id === Number(id))

  const filteredEvents = (dir, status) => {
    return events.value.filter((e) => {
      if (dir !== 'all' && e.direction !== dir) return false
      if (status !== 'all' && e.status !== status) return false
      return true
    })
  }

  const totalScore = (event) => Math.round(event.baseScore * event.difficultyCoeff)

  function selectEvent(event) {
    selectedEvent.value = event
  }

  function toggleJoin(event) {
    event.joined = !event.joined
  }

  function leaveReview(event, review) {
    event.reviewed = true
    event.review = review
  }

  return {
    events,
    selectedEvent,

    getEventById,
    filteredEvents,
    totalScore,

    selectEvent,
    toggleJoin,
    leaveReview,
  }
})
