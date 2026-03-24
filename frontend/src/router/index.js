import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: () => import('@/views/shared/HomeView.vue'),
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('@/views/auth/LoginView.vue'),
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/views/auth/RegisterView.vue'),
    },
    {
      path: '/rating',
      name: 'rating',
      component: () => import('@/views/shared/RatingView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/events/:id',
      name: 'event-detail',
      component: () => import('@/views/shared/EventDetailView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/profile',
      name: 'profile',
      component: () => import('@/views/participant/ProfileView.vue'),
      meta: { requiresAuth: true, allowedRoles: ['participant'] },
    },
    {
      path: '/events',
      name: 'events',
      component: () => import('@/views/participant/EventsView.vue'),
      meta: { requiresAuth: true, allowedRoles: ['participant'] },
    },
    {
      path: '/organizer/profile',
      name: 'organizer-profile',
      component: () => import('@/views/organizer/OrgProfileView.vue'),
      meta: { requiresAuth: true, allowedRoles: ['organizer'] },
    },
    {
      path: '/organizer/create',
      name: 'create-event',
      component: () => import('@/views/organizer/CreateEventsView.vue'),
      meta: { requiresAuth: true, allowedRoles: ['organizer'] },
    },
    {
      path: '/inspector',
      name: 'inspector',
      component: () => import('@/views/observer/InspectorView.vue'),
      meta: { requiresAuth: true, allowedRoles: ['observer'] },
    },
    {
      path: '/dashboard',
      name: 'dasboard',
      component: () => import('@/views/shared/DashboardView.vue'),
      meta: { requiresAuth: true },
    },
    {
      path: '/moderator',
      name: 'moderator',
      component: () => import('@/views/moderator/ModeratorView.vue'),
      meta: { requiresAuth: true },
    },
  ],
})

router.beforeEach((to, from, next) => {
  const auth = useAuthStore()
  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    next('/login')
    return
  }
  if (auth.isAuthenticated && (to.path === '/login' || to.path === '/register')) {
    next(getRedirectPathByRole(auth.role.value))
    return
  }
  if (to.meta.allowedRoles && !to.meta.allowedRoles.includes(auth.role)) {
    next(getRedirectPathByRole(auth.role.value))
    return
  }

  next()
})

function getRedirectPathByRole(role) {
  if (role === 'participant') return '/profile'
  if (role === 'organizer') return '/organizer/profile'
  if (role === 'observer') return '/inspector'
  return '/'
}

export default router
