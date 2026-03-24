import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(null)
  const user = ref(null)

  const isAuthenticated = computed(() => user.value !== null)

  const role = computed(() => user.value?.role || null)

  const isParticipant = computed(() => role.value === 'participant')
  const isOrganizer = computed(() => role.value === 'organizer')
  const isObserver = computed(() => role.value === 'observer')

  const login = (userData, tokenFromServer) => {
    token.value = tokenFromServer
    user.value = userData

    localStorage.setItem('authToken', token.value)
    localStorage.setItem('authUser', JSON.stringify(user.value))
  }

  const logout = () => {
    token.value = null
    user.value = null

    localStorage.removeItem('authToken')
    localStorage.removeItem('authUser')
  }

  const loadFromStorage = () => {
    try {
      const savedToken = localStorage.getItem('authToken')
      const savedUser = localStorage.getItem('authUser')

      if (savedToken && savedUser) {
        token.value = savedToken
        user.value = JSON.parse(savedUser)
      }
    } catch (e) {
      console.error('Ошибка загрузки из localStorage', e)
      logout()
    }
  }

  return {
    token,
    user,

    isAuthenticated,
    role,
    isParticipant,
    isOrganizer,
    isObserver,

    login,
    logout,
    loadFromStorage,
  }
})
