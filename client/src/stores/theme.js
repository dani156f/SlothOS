import { defineStore } from 'pinia'
import { ref, watch } from 'vue'

const STORAGE_KEY = 'slothos.theme'

export const useThemeStore = defineStore('theme', () => {
    const dark = ref(document.documentElement.classList.contains('dark'))

    watch(dark, (value) => {
        document.documentElement.classList.toggle('dark', value)
        try {
            localStorage.setItem(STORAGE_KEY, value ? 'dark' : 'light')
        } catch {

        }
    })

    function toggle() {
        dark.value = !dark.value
    }

    return { dark, toggle }
})
