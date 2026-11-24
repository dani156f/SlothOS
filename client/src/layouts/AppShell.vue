<template>
    <div class="desktop-wallpaper relative h-dvh min-h-[620px] overflow-hidden text-ink">
        <header class="absolute inset-x-0 top-0 z-20 flex h-12 items-center justify-between px-4 text-white md:px-6">
            <div class="flex items-center gap-2.5">
                <span class="grid size-7 place-items-center rounded-lg border border-white/15 bg-white/10 shadow-inner backdrop-blur-xl">
                    <Grid2X2 :size="13" />
                </span>
                <span class="text-[11px] font-bold tracking-[0.04em]">Sloth OS</span>
                <span class="hidden text-[9px] font-medium text-white/35 sm:inline">Personal Toolbox</span>
            </div>
            <div class="flex items-center gap-3 text-white/60">
                <span class="rounded-md border border-white/10 bg-white/8 px-2 py-1 text-[8px] font-bold uppercase tracking-[0.12em]">Private</span>
            </div>
        </header>

        <nav aria-label="Desktop applications" class="absolute left-3 top-16 z-10 grid grid-cols-2 gap-x-1 gap-y-3 sm:left-5 sm:grid-cols-1">
            <RouterLink
                v-for="app in apps"
                :key="app.href"
                :to="app.href"
                class="group flex w-[78px] flex-col items-center rounded-xl px-1 py-2 text-center text-white outline-none transition hover:bg-white/10 focus-visible:bg-white/10"
                @click="minimized = false">
                <span
                    class="grid size-11 place-items-center rounded-[15px] border border-white/25 bg-gradient-to-br shadow-[0_10px_25px_rgba(4,8,30,.28)] transition group-hover:-translate-y-0.5 group-hover:shadow-[0_14px_30px_rgba(4,8,30,.35)]"
                    :class="app.color">
                    <component :is="app.icon" :size="19" :stroke-width="1.8" />
                </span>
                <span class="mt-1.5 text-[10px] font-semibold text-white/90 [text-shadow:0_1px_5px_rgba(0,0,0,.5)]">{{ app.label }}</span>
            </RouterLink>
        </nav>

        <section
            v-show="!minimized"
            :aria-label="`${activeApp.label} application window`"
            class="absolute z-20 flex flex-col overflow-hidden border border-white/10 bg-canvas shadow-[0_24px_60px_rgba(0,0,0,.35)] transition-all duration-300"
            :class="maximized
                ? 'inset-x-2 bottom-[70px] top-12 rounded-2xl md:inset-x-3'
                : 'inset-x-3 bottom-[76px] top-[116px] rounded-[22px] sm:left-[112px] sm:top-[62px] md:bottom-[82px] md:left-[126px] md:right-6 lg:left-[154px] lg:right-10 lg:top-[68px]'">
            <div class="flex h-12 shrink-0 items-center border-b border-line bg-surface/68 px-3 backdrop-blur-xl">
                <div class="flex items-center gap-2.5">
                    <span class="grid size-7 place-items-center rounded-[9px] bg-gradient-to-br text-white shadow-sm" :class="activeApp.color">
                        <component :is="activeApp.icon" :size="13" />
                    </span>
                    <div>
                        <p class="text-[11px] font-bold leading-none text-ink">{{ activeApp.label }}</p>
                    </div>
                </div>
                <div class="ml-auto flex items-center gap-1">
                    <button
                        type="button"
                        :aria-label="maximized ? `Restore ${activeApp.label}` : `Maximize ${activeApp.label}`"
                        :class="windowButtonClass"
                        @click="maximized = !maximized">
                        <Minimize2 v-if="maximized" :size="11" />
                        <Maximize2 v-else :size="11" />
                    </button>
                    <button
                        type="button"
                        :aria-label="`Close ${activeApp.label}`"
                        class="grid size-7 place-items-center rounded-lg text-muted transition hover:bg-danger-soft hover:text-danger"
                        @click="minimized = true">
                        <X :size="13" />
                    </button>
                </div>
            </div>
            <main class="min-h-0 flex-1 overflow-y-auto p-4 sm:p-5 md:p-7 lg:p-8">
                <RouterView />
            </main>
        </section>

        <div class="absolute inset-x-0 bottom-3 z-40 flex justify-center px-3">
            <div ref="taskbar" class="relative flex h-[58px] w-full max-w-[670px] items-center rounded-[19px] border border-white/15 bg-[#0E0F11]/82 px-2 shadow-[0_20px_55px_rgba(3,5,20,.45)] backdrop-blur-2xl sm:px-3">
                <button
                    type="button"
                    class="grid size-10 shrink-0 place-items-center rounded-[13px] border transition"
                    :class="menuOpen
                        ? 'border-white/25 bg-white text-[#252529]'
                        : 'border-white/10 bg-white/8 text-white hover:bg-white/14'"
                    aria-label="Open system menu"
                    :aria-expanded="menuOpen"
                    @click="menuOpen = !menuOpen">
                    <Grid2X2 :size="16" />
                </button>

                <div class="mx-2 h-7 w-px bg-white/10 sm:mx-3"></div>

                <nav aria-label="Open applications" class="flex min-w-0 flex-1 items-center gap-1">
                    <RouterLink
                        v-for="app in apps"
                        :key="app.href"
                        :to="app.href"
                        :aria-label="app.label"
                        class="relative grid size-10 shrink-0 place-items-center rounded-[13px] transition"
                        :class="isActive(app) ? 'bg-white/15' : 'hover:bg-white/9'"
                        @click="minimized = false">
                        <span class="grid size-7 place-items-center rounded-[9px] bg-gradient-to-br text-white shadow-md" :class="app.color">
                            <component :is="app.icon" :size="13" />
                        </span>
                        <span v-if="isActive(app)" class="absolute -bottom-1 size-1 rounded-full bg-white/90"></span>
                    </RouterLink>
                </nav>

                <div class="mr-2 hidden h-7 w-px bg-white/10 sm:block"></div>
                <div class="hidden items-center gap-2 sm:flex">
                    <div class="min-w-14 text-right">
                        <p class="text-[11px] font-semibold tabular-nums text-white">{{ time }}</p>
                        <p class="text-[8px] font-medium text-white/45">{{ day }}</p>
                    </div>
                </div>

                <div v-if="menuOpen" class="absolute bottom-[70px] left-0 w-[280px] overflow-hidden rounded-[22px] border border-white/18 bg-[#18191C]/94 p-3 text-white shadow-2xl backdrop-blur-2xl">
                    <div class="rounded-2xl bg-white/7 p-3">
                        <div class="flex items-center gap-3">
                            <span class="grid size-10 shrink-0 place-items-center rounded-[13px] bg-gradient-to-br from-[#E4672E] to-[#A34535] text-[11px] font-bold">
                                {{ initials }}
                            </span>
                            <div class="min-w-0">
                                <p class="truncate text-xs font-bold">{{ name }}</p>
                                <p class="truncate text-[9px] text-white/40">{{ auth.user?.email }}</p>
                            </div>
                        </div>
                    </div>

                    <p class="px-2 pb-2 pt-4 text-[8px] font-bold uppercase tracking-[0.18em] text-white/30">System</p>
                    <RouterLink
                        to="/settings"
                        class="flex items-center gap-3 rounded-xl px-3 py-2.5 text-[11px] font-semibold transition"
                        :class="route.path === '/settings' ? 'bg-white/10 text-white' : 'text-white/65 hover:bg-white/8 hover:text-white'"
                        @click="minimized = false">
                        <Settings :size="14" />
                        Settings
                    </RouterLink>
                    <button
                        type="button"
                        role="switch"
                        :aria-checked="theme.dark"
                        class="flex w-full items-center gap-3 rounded-xl px-3 py-2.5 text-[11px] font-semibold text-white/65 transition hover:bg-white/8 hover:text-white"
                        @click="theme.toggle()">
                        <Moon :size="14" />
                        Dark mode
                        <span class="relative ml-auto h-4 w-7 rounded-full transition" :class="theme.dark ? 'bg-[#E4672E]' : 'bg-white/15'">
                            <span class="absolute left-0.5 top-0.5 size-3 rounded-full bg-white transition" :class="theme.dark ? 'translate-x-3' : 'translate-x-0'"></span>
                        </span>
                    </button>
                    <button
                        type="button"
                        class="flex w-full items-center gap-3 rounded-xl px-3 py-2.5 text-[11px] font-semibold text-white/65 transition hover:bg-[#C94C3A]/12 hover:text-[#E98B7C]"
                        @click="logout">
                        <LogOut :size="14" />
                        Sign out
                    </button>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup>
    import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { Grid2X2, LayoutDashboard, LogOut, Maximize2, Minimize2, Moon, Settings, X } from 'lucide-vue-next'
    import { useAuthStore } from '@/stores/auth'
    import { useThemeStore } from '@/stores/theme'
    import { tools, useToolsStore } from '@/stores/tools'

    const route = useRoute()
    const router = useRouter()
    const auth = useAuthStore()
    const theme = useThemeStore()
    const toolsStore = useToolsStore()

    const looks = {
        overview: { color: 'from-[#E4672E] to-[#F09A55]' },
        notes: { color: 'from-[#E6A23C] to-[#D46A2F]' },
        tasks: { color: 'from-[#C94C3A] to-[#8F3026]' },
        vault: { color: 'from-[#51545A] to-[#292B2F]' },
        settings: { color: 'from-[#51545A] to-[#292B2F]' },
    }

    const overview = { id: 'overview', href: '/', label: 'Overview', icon: LayoutDashboard, ...looks.overview }
    const settings = { id: 'settings', href: '/settings', label: 'Settings', icon: Settings, ...looks.settings }

    const apps = computed(() => [
        overview,
        ...tools
            .filter((tool) => toolsStore.isEnabled(tool.id))
            .map((tool) => ({ ...tool, ...looks[tool.id] })),
    ])

    const isActive = (app) => route.path === app.href

    const activeApp = computed(() => [...apps.value, settings].find(isActive) ?? overview)

    const minimized = ref(false)
    const maximized = ref(false)
    const menuOpen = ref(false)
    const taskbar = ref(null)

    watch(() => route.path, () => {
        minimized.value = false
        menuOpen.value = false
    })

    // Close the system menu when clicking outside the taskbar
    function closeMenuOutside(event) {
        if (menuOpen.value && !taskbar.value?.contains(event.target)) {
            menuOpen.value = false
        }
    }

    const now = ref(new Date())
    let timer

    onMounted(() => {
        timer = setInterval(() => (now.value = new Date()), 30_000)
        document.addEventListener('pointerdown', closeMenuOutside)
    })

    onBeforeUnmount(() => {
        clearInterval(timer)
        document.removeEventListener('pointerdown', closeMenuOutside)
    })

    const time = computed(() => now.value.toLocaleTimeString('en', { hour: '2-digit', minute: '2-digit' }))
    const day = computed(() => now.value.toLocaleDateString('en', { day: '2-digit', month: 'short' }))

    const windowButtonClass = 'grid size-7 place-items-center rounded-lg text-muted transition hover:bg-subtle hover:text-ink-soft'

    const name = computed(() => auth.user?.displayName?.trim() || 'Your workspace')

    const initials = computed(() => name.value
        .split(' ')
        .map((part) => part[0])
        .join('')
        .slice(0, 2)
        .toUpperCase())

    async function logout() {
        await auth.logout()
        router.push({ name: 'login' })
    }
</script>
