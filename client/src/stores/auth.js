import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useAuthStore = defineStore('auth', () => {
    // { email, displayName, isAdmin, disabledTools } when signed in
    const user = ref(null)

    async function fetchUser() {
        const response = await fetch('/api/auth/me')
        user.value = response.ok ? await response.json() : null
        return user.value
    }

    async function logout() {
        await fetch('/api/auth/logout', { method: 'POST' })
        user.value = null
    }

    return { user, fetchUser, logout }
})
