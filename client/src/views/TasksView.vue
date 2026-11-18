<template>
    <PageHeading
        eyebrow="Action list"
        title="Tasks"
        description="Keep the next important thing visible, then enjoy checking it off." />

    <div class="grid gap-6 xl:grid-cols-[1fr_300px]">
        <section class="rounded-3xl border border-[#e0e4df] bg-white/70 p-4 shadow-[0_8px_40px_rgba(23,34,28,.035)] sm:p-6">
            <form class="mb-6 flex flex-col gap-2 rounded-2xl border border-[#dfe4df] bg-[#f6f7f4] p-2 sm:flex-row" @submit.prevent="create">
                <div class="flex flex-1 items-center gap-3 px-2">
                    <Plus :size="15" class="text-[#748077]" />
                    <input
                        ref="titleInput"
                        v-model="draft.title"
                        maxlength="180"
                        placeholder="What needs to get done?"
                        class="w-full bg-transparent py-2.5 text-sm outline-none placeholder:text-[#9ca49e]" />
                </div>
                <select v-model="draft.priority" class="rounded-xl border border-[#e0e4df] bg-white px-3 py-2.5 text-xs font-semibold outline-none">
                    <option value="low">Low priority</option>
                    <option value="medium">Medium</option>
                    <option value="high">High priority</option>
                </select>
                <button :disabled="pending" class="rounded-xl bg-[#17221c] px-5 py-2.5 text-xs font-bold text-white disabled:opacity-60">
                    Add task
                </button>
            </form>

            <div class="mb-4 flex items-center gap-2">
                <button
                    v-for="item in filters"
                    :key="item"
                    class="rounded-lg px-3 py-1.5 text-[10px] font-bold capitalize"
                    :class="filter === item ? 'bg-[#dfe9e2] text-[#365640]' : 'text-[#8a948d] hover:bg-[#f0f2ef]'"
                    @click="filter = item">
                    {{ item }}
                </button>
                <span class="ml-auto text-[10px] font-semibold text-[#9aa29c]">{{ visible.length }} items</span>
            </div>

            <p v-if="message" class="mb-4 rounded-xl bg-[#f7e8e4] px-4 py-3 text-xs text-[#9d4d40]">{{ message }}</p>

            <div class="space-y-2">
                <div
                    v-for="task in visible"
                    :key="task.id"
                    class="group flex items-center gap-3 rounded-xl border border-transparent px-3 py-3 transition hover:border-[#e1e5e0] hover:bg-white">
                    <button
                        :disabled="pending"
                        :aria-label="task.completed ? `Mark ${task.title} incomplete` : `Complete ${task.title}`"
                        class="grid size-6 shrink-0 place-items-center rounded-lg border"
                        :class="task.completed ? 'border-[#577762] bg-[#577762] text-white' : 'border-[#cbd2cc] text-transparent hover:border-[#6c8b75]'"
                        @click="toggle(task)">
                        <Check v-if="task.completed" :size="13" :stroke-width="3" />
                        <Circle v-else :size="10" />
                    </button>
                    <p class="min-w-0 flex-1 text-[13px] font-semibold" :class="task.completed ? 'text-[#9aa29c] line-through' : 'text-[#354039]'">
                        {{ task.title }}
                    </p>
                    <span class="rounded-full px-2.5 py-1 text-[8px] font-bold uppercase tracking-wider" :class="priorityStyle[task.priority]">
                        {{ task.priority }}
                    </span>
                    <button
                        :aria-label="`Delete ${task.title}`"
                        class="grid size-8 place-items-center rounded-lg text-[#9aa29c] opacity-0 hover:bg-[#f5e6e2] hover:text-[#a2574b] group-hover:opacity-100 focus:opacity-100"
                        @click="deleting = task">
                        <Trash2 :size="13" />
                    </button>
                </div>

                <div v-if="loaded && !visible.length" class="grid min-h-48 place-items-center text-center">
                    <div>
                        <span class="mx-auto mb-3 grid size-10 place-items-center rounded-2xl bg-[#e3ede6] text-[#55705d]">
                            <Check :size="16" />
                        </span>
                        <p class="text-xs font-bold">Nothing here</p>
                        <p class="mt-1 text-[11px] text-[#919a93]">Your list is wonderfully clear.</p>
                    </div>
                </div>
            </div>
        </section>

        <aside class="space-y-4">
            <div class="rounded-3xl bg-[#17221c] p-6 text-white">
                <p class="text-[9px] font-bold uppercase tracking-[0.18em] text-[#93aa9b]">Progress</p>
                <p class="mt-3 text-4xl font-semibold tracking-[-0.05em]">{{ Math.round(progress) }}%</p>
                <div class="mt-5 h-1.5 overflow-hidden rounded-full bg-white/10">
                    <div class="h-full rounded-full bg-[#9dc7a9] transition-[width]" :style="{ width: `${progress}%` }"></div>
                </div>
                <p class="mt-3 text-[10px] text-white/45">{{ completedCount }} of {{ tasks.length }} tasks complete</p>
            </div>
        </aside>
    </div>

    <ConfirmDelete
        v-if="deleting"
        title="Delete this task?"
        :name="deleting.title"
        :pending="pending"
        @cancel="deleting = null"
        @confirm="remove" />
</template>

<script setup>
    import { computed, onMounted, reactive, ref } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { Check, Circle, Plus, Trash2 } from 'lucide-vue-next'
    import PageHeading from '@/components/PageHeading.vue'
    import ConfirmDelete from '@/components/ConfirmDelete.vue'

    const route = useRoute()
    const router = useRouter()

    const filters = ['all', 'open', 'done']

    const priorityStyle = {
        low: 'bg-[#e5eee7] text-[#54705c]',
        medium: 'bg-[#eee9dd] text-[#7d6b43]',
        high: 'bg-[#f2e3df] text-[#9a574b]',
    }

    const tasks = ref([])
    const loaded = ref(false)
    const filter = ref('all')
    const message = ref('')
    const pending = ref(false)

    const draft = reactive({ title: '', priority: 'medium' })
    const titleInput = ref(null)
    const deleting = ref(null)

    const visible = computed(() => tasks.value.filter((task) =>
        filter.value === 'all' || (filter.value === 'done' ? task.completed : !task.completed)))

    const completedCount = computed(() => tasks.value.filter((task) => task.completed).length)

    const progress = computed(() => tasks.value.length ? (completedCount.value / tasks.value.length) * 100 : 0)

    // Same order as the API: open first, then newest first
    const sortTasks = (list) => [...list].sort((a, b) =>
        a.completed - b.completed || new Date(b.createdAt) - new Date(a.createdAt))

    onMounted(async () => {
        // /tasks?new focuses the input, e.g. from "Plan my day" on the dashboard
        if (route.query.new !== undefined) {
            router.replace({ query: {} })
            titleInput.value?.focus()
        }

        try {
            const response = await fetch('/api/tasks')
            if (!response.ok) throw new Error()
            tasks.value = await response.json()
        } catch {
            message.value = 'Your tasks could not be loaded.'
        } finally {
            loaded.value = true
        }
    })

    async function send(url, options, errorMessage) {
        pending.value = true
        message.value = ''

        try {
            const response = await fetch(url, {
                ...options,
                headers: { 'Content-Type': 'application/json' },
            })

            if (!response.ok) {
                const problem = await response.json().catch(() => ({}))
                message.value = Object.values(problem.errors ?? {})[0]?.[0] ?? errorMessage
                return null
            }

            return response.status === 204 ? true : await response.json()
        } catch {
            message.value = errorMessage
            return null
        } finally {
            pending.value = false
        }
    }

    async function create() {
        if (!draft.title.trim()) {
            titleInput.value?.focus()
            return
        }

        const task = await send('/api/tasks', { method: 'POST', body: JSON.stringify(draft) }, 'The task could not be saved.')
        if (task) {
            tasks.value = sortTasks([task, ...tasks.value])
            draft.title = ''
            titleInput.value?.focus()
        }
    }

    async function toggle(task) {
        const updated = await send(`/api/tasks/${task.id}`, {
            method: 'PATCH',
            body: JSON.stringify({ completed: !task.completed }),
        }, 'The task could not be updated.')

        if (updated) {
            tasks.value = sortTasks(tasks.value.map((t) => (t.id === updated.id ? updated : t)))
        }
    }

    async function remove() {
        const task = deleting.value
        const ok = await send(`/api/tasks/${task.id}`, { method: 'DELETE' }, 'The task could not be deleted.')

        if (ok) {
            tasks.value = tasks.value.filter((t) => t.id !== task.id)
        }
        deleting.value = null
    }
</script>
