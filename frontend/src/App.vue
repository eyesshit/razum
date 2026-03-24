<script setup>
import AppHeader from './components/ui/AppHeader.vue'
import AppSideBar from './components/ui/AppSideBar.vue'
import LoginView from './views/auth/LoginView.vue'
import RegisterView from './views/auth/RegisterView.vue'
import InspectorView from './views/observer/InspectorView.vue'
import CreateEventsView from './views/organizer/CreateEventsView.vue'
import OrgProfileView from './views/organizer/OrgProfileView.vue'
import EventsView from './views/participant/EventsView.vue'
import ProfileView from './views/participant/ProfileView.vue'
import EventDetailView from './views/shared/EventDetailView.vue'
import HomeView from './views/shared/HomeView.vue'
import RatingView from './views/shared/RatingView.vue'
import router from './router'
import { useAuthStore } from './stores/auth'

const auth = useAuthStore()
</script>

<template>
  <div
    class="flex flex-col h-screen bg-gradient-to-br from-gray-900 via-indigo-950 to-purple-950 p-3"
  >
    <AppHeader></AppHeader>

    <div class="flex-1 flex min-h-0">
      <AppSideBar />
      <RouterView />
    </div>
  </div>
</template>

<style scoped></style>
