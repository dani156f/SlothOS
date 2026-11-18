<template>
    <div class="min-h-screen bg-[#f5f6f2] text-[#18201c]">

        <aside class="fixed inset-y-0 left-0 z-30 hidden w-[248px] flex-col border-r border-black/6 bg-[#f5f6f2] p-5 lg:flex">
            <RouterLink to="/" class="mb-9 flex items-center gap-3 px-2">
                <span class="grid size-9 place-items-center rounded-xl bg-[#17221c] text-white shadow-sm">
                    <Command :size="17" :stroke-width="2.4" />
                </span>
                <span>
                    <span class="block text-[15px] font-bold tracking-[-0.02em]">Sloth OS</span>
                    <span class="block text-[10px] font-semibold uppercase tracking-[0.16em] text-[#849087]">Personal Toolbox</span>
                </span>
            </RouterLink>

            <p class="mb-2 px-3 text-[10px] font-bold uppercase tracking-[0.18em] text-[#9aa39d]">Workspace</p>
            <nav class="space-y-1">
                <RouterLink
                    v-for="item in nav"
                    :key="item.href"
                    :to="item.href"
                    class="group flex items-center gap-3 rounded-xl px-3 py-2.5 text-[13px] font-semibold transition"
                    :class="isActive(item)
                        ? 'bg-[#17221c] text-white shadow-[0_8px_24px_rgba(20,34,26,0.12)]'
                        : 'text-[#667169] hover:bg-white/80 hover:text-[#18201c]'">
                    <component :is="item.icon" :size="16" :stroke-width="isActive(item) ? 2.3 : 1.9" />
                    {{ item.label }}
                    <span v-if="item.label === 'Vault'" class="ml-auto rounded-full bg-[#dceee2] px-2 py-0.5 text-[8px] font-bold uppercase tracking-wider text-[#386548]">Beta</span>
                </RouterLink>
            </nav>

            <div class="mt-6 border-t border-black/6 pt-6">
                <p class="mb-2 px-3 text-[10px] font-bold uppercase tracking-[0.18em] text-[#9aa39d]">System</p>
                <button class="flex w-full items-center gap-3 rounded-xl px-3 py-2.5 text-[13px] font-semibold text-[#7b847e] transition hover:bg-white/80 hover:text-[#18201c]">
                    <Settings :size="16" />
                    Settings
                </button>
            </div>

            <div class="mt-auto rounded-2xl border border-[#dfe4df] bg-white/70 p-3.5">
                <div class="flex items-center gap-3">
                    <div class="grid size-9 shrink-0 place-items-center rounded-full bg-[#dceee2] text-[11px] font-bold text-[#325a40]">
                        {{ initials }}
                    </div>
                    <div class="min-w-0">
                        <p class="truncate text-xs font-bold">{{ name }}</p>
                        <p class="truncate text-[10px] text-[#8a948d]">{{ auth.user?.email }}</p>
                    </div>
                    <button
                        type="button"
                        aria-label="Sign out"
                        class="ml-auto grid size-8 place-items-center rounded-lg text-[#879189] hover:bg-[#edf0ec] hover:text-[#26332b]"
                        @click="logout">
                        <LogOut :size="14" />
                    </button>
                </div>
            </div>
        </aside>

        <div class="lg:pl-[248px]">
            <header class="sticky top-0 z-20 flex h-[72px] items-center justify-between border-b border-black/5 bg-[#f5f6f2]/90 px-5 backdrop-blur-xl md:px-8 lg:px-10">
                <RouterLink to="/" class="flex items-center gap-2 lg:hidden">
                    <span class="grid size-8 place-items-center rounded-xl bg-[#17221c] text-white">
                        <Command :size="15" />
                    </span>
                    <span class="text-sm font-bold">Sloth OS</span>
                </RouterLink>

                <div class="hidden w-full max-w-[390px] items-center gap-2.5 rounded-xl border border-[#dde1dc] bg-white/70 px-3.5 py-2.5 text-[#8e9790] md:flex">
                    <Search :size="15" />
                    <span class="text-xs">Search anything...</span>
                </div>

                <div class="flex items-center gap-2">
                    <button aria-label="Notifications" class="relative grid size-9 place-items-center rounded-xl border border-[#dfe3de] bg-white/70 text-[#657068] hover:bg-white">
                        <Bell :size="15" />
                        <span class="absolute right-2 top-2 size-1.5 rounded-full bg-[#e17c66] ring-2 ring-white"></span>
                    </button>
                </div>
            </header>

            <main class="mx-auto min-h-[calc(100vh-72px)] max-w-[1440px] px-5 pb-28 pt-7 md:px-8 md:pt-9 lg:px-10 lg:pb-12">
                <RouterView />
            </main>
        </div>

        <nav class="fixed inset-x-3 bottom-3 z-40 flex items-center justify-around rounded-2xl border border-white/60 bg-[#17221c]/95 p-1.5 shadow-2xl backdrop-blur-xl lg:hidden">
            <RouterLink
                v-for="item in nav"
                :key="item.href"
                :to="item.href"
                class="flex min-w-16 flex-col items-center gap-1 rounded-xl px-3 py-2 text-[9px] font-semibold"
                :class="isActive(item) ? 'bg-white text-[#17221c]' : 'text-white/55'">
                <component :is="item.icon" :size="16" />
                {{ item.label }}
            </RouterLink>
        </nav>
    </div>
</template>

<script setup>
    import { computed } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { Bell, CheckSquare2, Command, FileText, LayoutDashboard, LockKeyhole, LogOut, Search, Settings, Sparkles } from 'lucide-vue-next'
    import { useAuthStore } from '@/stores/auth'

    const route = useRoute()
    const router = useRouter()
    const auth = useAuthStore()

    const nav = [
        { href: '/', label: 'Overview', icon: LayoutDashboard },
        { href: '/notes', label: 'Notes', icon: FileText },
        { href: '/tasks', label: 'Tasks', icon: CheckSquare2 },
        { href: '/vault', label: 'Vault', icon: LockKeyhole },
    ]

    const isActive = (item) => route.path === item.href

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
