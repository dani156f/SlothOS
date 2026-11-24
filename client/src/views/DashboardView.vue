<template>
    <div class="mb-7 flex flex-col justify-between gap-5 border-b border-line pb-6 md:flex-row md:items-end">
        <div>
            <p class="mb-2 text-[9px] font-bold uppercase tracking-[0.2em] text-accent">{{ date }}</p>
            <h1 class="text-[30px] font-semibold tracking-[-0.05em] text-ink md:text-[38px]">Good to see you, {{ firstName }}.</h1>
            <p class="mt-2 text-[12px] text-muted">Here's what's happening in your space today.</p>
        </div>
        <div class="flex items-center gap-2">
            <RouterLink :to="{ name: 'notes', query: { new: null } }" class="flex items-center gap-2 rounded-xl border border-line bg-surface/75 px-4 py-2.5 text-xs font-bold text-ink-soft hover:bg-surface">
                <Plus :size="14" /> Quick note
            </RouterLink>
            <RouterLink :to="{ name: 'tasks', query: { new: null } }" class="flex items-center gap-2 rounded-xl bg-primary px-4 py-2.5 text-xs font-bold text-white shadow-[0_8px_20px_rgba(228,103,46,.2)] hover:bg-primary-hover">
                Plan my day <ArrowRight :size="14" />
            </RouterLink>
        </div>
    </div>

    <section class="mb-6 grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
        <div v-for="stat in stats" :key="stat.label" class="rounded-2xl border border-line bg-surface/65 p-4.5 shadow-[0_8px_30px_rgba(37,38,59,.025)]">
            <div class="flex items-start justify-between">
                <div>
                    <p class="text-[10px] font-bold uppercase tracking-[0.14em] text-muted">{{ stat.label }}</p>
                    <p class="mt-2 text-2xl font-semibold tracking-[-0.04em]">{{ stat.value }}</p>
                </div>
                <span class="grid size-9 place-items-center rounded-xl" :class="stat.tint">
                    <component :is="stat.icon" :size="15" />
                </span>
            </div>
            <p class="mt-4 text-[10px] font-medium text-muted">{{ stat.detail }}</p>
        </div>
    </section>

    <div class="grid gap-6 xl:grid-cols-[1.4fr_.9fr]">
        <section class="rounded-3xl border border-line bg-surface/70 p-5 shadow-[0_8px_40px_rgba(37,38,59,.03)] md:p-6">
            <div class="mb-5 flex items-center justify-between">
                <div>
                    <p class="text-[10px] font-bold uppercase tracking-[0.16em] text-muted">Next up</p>
                    <h2 class="mt-1 text-lg font-semibold tracking-[-0.03em]">Today's tasks</h2>
                </div>
                <RouterLink to="/tasks" class="text-[10px] font-bold text-accent hover:underline">View all</RouterLink>
            </div>

            <div class="space-y-2">
                <div
                    v-for="(task, index) in focusTasks"
                    :key="task.id"
                    class="flex items-center gap-4 rounded-xl border border-transparent px-3 py-3 hover:border-line hover:bg-surface">
                    <span class="grid size-7 place-items-center rounded-lg bg-subtle text-[10px] font-bold text-muted">
                        {{ String(index + 1).padStart(2, '0') }}
                    </span>
                    <p class="min-w-0 flex-1 truncate text-[12px] font-semibold text-ink-soft">{{ task.title }}</p>
                    <span class="rounded-full px-2.5 py-1 text-[8px] font-bold uppercase tracking-wider" :class="priorityClass[task.priority] ?? priorityClass.medium">
                        {{ task.priority }}
                    </span>
                </div>

                <div v-if="!openTasks.length" class="grid min-h-44 place-items-center text-center">
                    <div>
                        <span class="mx-auto mb-3 grid size-10 place-items-center rounded-2xl bg-mint text-mint-ink">
                            <Check :size="16" />
                        </span>
                        <p class="text-xs font-bold">Your day is wide open</p>
                        <p class="mt-1 text-[10px] text-muted">Add a task when you're ready.</p>
                    </div>
                </div>
            </div>
        </section>

        <section class="rounded-3xl bg-gradient-to-br from-panel to-panel-deep p-6 text-white shadow-[0_18px_40px_rgba(36,76,131,.22)]">
            <div class="flex items-start justify-between">
                <span class="grid size-10 place-items-center rounded-2xl bg-white/8 text-[#E7B17D]">
                    <Clock3 :size="17" />
                </span>
                <span class="rounded-full bg-white/10 px-2.5 py-1 text-[8px] font-bold uppercase tracking-wider text-[#E7B17D]">Live</span>
            </div>
            <p class="mt-8 text-[10px] font-bold uppercase tracking-[0.18em] text-white/42">Placeholder</p>
            <h2 class="mt-2 text-2xl font-semibold leading-tight tracking-[-0.04em]">Placeholder</h2>
            <div class="mt-8 h-1.5 overflow-hidden rounded-full bg-white/10">
                <div class="h-full w-[68%] rounded-full bg-[#E99A4A]"></div>
            </div>
            <div class="mt-3 flex justify-between text-[9px] font-semibold text-white/38">
                <span>Placeholder</span>
                <span>68%</span>
            </div>
        </section>
    </div>

    <section class="mt-6">
        <div class="mb-4 flex items-center justify-between">
            <div>
                <p class="text-[10px] font-bold uppercase tracking-[0.16em] text-muted">Toolbox</p>
                <h2 class="mt-1 text-lg font-semibold tracking-[-0.03em]">Your tools</h2>
            </div>
        </div>

        <div class="grid gap-3 md:grid-cols-3">
            <RouterLink
                v-for="tool in tools"
                :key="tool.title"
                :to="tool.href"
                class="group rounded-2xl border border-line bg-surface/60 p-5 transition hover:-translate-y-0.5 hover:bg-surface hover:shadow-[0_12px_35px_rgba(37,38,59,.06)]">
                <span class="grid size-10 place-items-center rounded-2xl" :class="tool.color">
                    <component :is="tool.icon" :size="16" />
                </span>
                <h3 class="mt-5 text-sm font-bold">{{ tool.title }}</h3>
                <p class="mt-2 text-[11px] leading-5 text-muted">{{ tool.text }}</p>
                <ArrowRight :size="14" class="mt-5 text-muted transition group-hover:translate-x-1 group-hover:text-ink-soft" />
            </RouterLink>
        </div>
    </section>
</template>

<script setup>
    import { computed, onMounted, ref } from 'vue'
    import { ArrowRight, Check, CheckSquare2, Clock3, Code2, FileText, LockKeyhole, Plus, TrendingUp } from 'lucide-vue-next'
    import { useAuthStore } from '@/stores/auth'

    const auth = useAuthStore()

    const firstName = computed(() => auth.user?.displayName?.split(' ')[0] || 'there')

    const date = new Intl.DateTimeFormat('en', { weekday: 'long', month: 'long', day: 'numeric' }).format(new Date())

    const tasks = ref([])
    const openTasks = computed(() => tasks.value.filter((task) => !task.completed))
    const focusTasks = computed(() => openTasks.value.slice(0, 4))
    const completedCount = computed(() => tasks.value.length - openTasks.value.length)

    const notesCount = ref(0)

    onMounted(async () => {
        const [notesResponse, tasksResponse] = await Promise.all([fetch('/api/notes'), fetch('/api/tasks')])

        if (notesResponse.ok) {
            notesCount.value = (await notesResponse.json()).length
        }
        if (tasksResponse.ok) {
            tasks.value = await tasksResponse.json()
        }
    })

    const stats = computed(() => [
        { label: 'Open tasks', value: openTasks.value.length, icon: CheckSquare2, tint: 'bg-mint text-mint-ink' },
        { label: 'Notes saved', value: notesCount.value, icon: FileText, tint: 'bg-lilac text-lilac-ink' },
        { label: 'Completed tasks', value: completedCount.value, icon: Check, tint: 'bg-sand text-sand-ink' },
        {
            label: 'Placeholder',
            value: openTasks.value.length ? `${Math.max(10, 100 - openTasks.value.length * 8)}%` : '100%',
            icon: TrendingUp,
            tint: 'bg-sky text-sky-ink',
        },
    ])

    const priorityClass = {
        high: 'bg-danger-soft text-danger',
        medium: 'bg-sand text-sand-ink',
        low: 'bg-mint text-mint-ink',
    }

    const tools = [
        { href: '/notes', title: 'Notes', text: 'Capture snippets, ideas, and reference material.', icon: FileText, color: 'bg-mint text-mint-ink' },
    ]
</script>
