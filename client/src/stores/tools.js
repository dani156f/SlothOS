import { defineStore } from 'pinia'
import { computed } from 'vue'
import { CheckSquare2, FileText, LockKeyhole } from 'lucide-vue-next'
import { useAuthStore } from '@/stores/auth'

export const tools = [
    { id: 'notes', href: '/notes', label: 'Notes', description: 'Capture snippets, ideas, and reference material.', icon: FileText },
    { id: 'tasks', href: '/tasks', label: 'Tasks', description: 'Keep track of what needs to get done.', icon: CheckSquare2 },
    { id: 'vault', href: '/vault', label: 'Vault', description: 'Secure storage for private information.', icon: LockKeyhole },
]

// Disabled tools are saved on the signed-in user's account
export const useToolsStore = defineStore('tools', () => {
    const auth = useAuthStore()

    const disabled = computed(() => auth.user?.disabledTools ?? [])

    const isEnabled = (id) => !disabled.value.includes(id)

    async function toggle(id) {
        const previous = disabled.value
        const next = isEnabled(id)
            ? [...previous, id]
            : previous.filter((item) => item !== id)

        // Update right away, then roll back if the save fails
        auth.user.disabledTools = next

        const response = await fetch('/api/settings/tools', {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ disabledTools: next }),
        })

        if (!response.ok) {
            auth.user.disabledTools = previous
        }
    }

    return { disabled, isEnabled, toggle }
})
