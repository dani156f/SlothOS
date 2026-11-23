import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import AppShell from '@/layouts/AppShell.vue'
import DashboardView from '@/views/DashboardView.vue'

const router = createRouter({
    history: createWebHistory(),
    routes: [
        { path: '/login', name: 'login', component: () => import('@/views/AuthView.vue') },
        { path: '/register', name: 'register', component: () => import('@/views/AuthView.vue') },
        {
            path: '/',
            component: AppShell,
            meta: { requiresAuth: true },
            children: [
                { path: '', name: 'dashboard', component: DashboardView },
                { path: 'notes', name: 'notes', component: () => import('@/views/NotesView.vue') },
                { path: 'tasks', name: 'tasks', component: () => import('@/views/TasksView.vue') },
                { path: 'settings', name: 'settings', component: () => import('@/views/SettingsView.vue') },
            ],
        },
        { path: '/:pathMatch(.*)*', redirect: '/' },
    ],
})

router.beforeEach(async (to) => {
    if (!to.meta.requiresAuth) {
        return
    }

    const auth = useAuthStore()
    if (!auth.user && !(await auth.fetchUser())) {
        return { name: 'login' }
    }
})

export default router
