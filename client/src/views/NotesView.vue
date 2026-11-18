<template>
    <PageHeading
        eyebrow="Knowledge base"
        title="Notes"
        description="A lightweight place for ideas, code snippets, research, and everything you want to remember." />

    <div class="mb-7 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div class="flex w-full max-w-sm items-center gap-2 rounded-xl border border-line bg-surface/70 px-3.5 py-2.5 text-muted">
            <Search :size="15" />
            <input
                v-model="query"
                placeholder="Search your notes"
                class="w-full bg-transparent text-xs text-ink-soft outline-none placeholder:text-faint" />
        </div>
        <button
            class="flex items-center justify-center gap-2 rounded-xl bg-ink px-4 py-2.5 text-xs font-bold text-on-ink shadow-sm hover:bg-ink-hover"
            @click="openModal()">
            <Plus :size="14" /> New note
        </button>
    </div>

    <p v-if="message" class="mb-5 rounded-xl bg-danger-soft px-4 py-3 text-xs text-danger">{{ message }}</p>

    <div v-if="visible.length" class="columns-1 gap-4 sm:columns-2 xl:columns-3">
        <article
            v-for="note in visible"
            :key="note.id"
            class="group mb-4 cursor-pointer break-inside-avoid rounded-2xl border p-5 transition hover:shadow-[0_12px_35px_rgba(23,34,28,.06)]"
            :class="tones[note.tone] ?? tones.mint"
            @click="openModal(note)">
            <div class="mb-7 flex items-start justify-between gap-4">
                <span class="grid size-8 place-items-center rounded-xl bg-surface/55 text-mint-ink">
                    <FileText :size="14" />
                </span>
                <div class="flex gap-1 opacity-0 transition group-hover:opacity-100 focus-within:opacity-100">
                    <button
                        :aria-label="`Edit ${note.title}`"
                        class="grid size-8 place-items-center rounded-lg text-muted hover:bg-surface/60 hover:text-ink-soft"
                        @click.stop="openModal(note)">
                        <Pencil :size="14" />
                    </button>
                    <button
                        :aria-label="`Delete ${note.title}`"
                        class="grid size-8 place-items-center rounded-lg text-muted hover:bg-surface/60 hover:text-danger"
                        @click.stop="deleting = note">
                        <Trash2 :size="14" />
                    </button>
                </div>
            </div>
            <h2 class="text-[15px] font-bold tracking-[-0.02em]">{{ note.title }}</h2>
            <p class="mt-2 whitespace-pre-wrap text-[12px] leading-5 text-ink-soft">{{ note.body }}</p>
            <p class="mt-5 text-[9px] font-bold uppercase tracking-[0.14em] text-muted">Updated {{ formatDate(note.updatedAt) }}</p>
        </article>
    </div>

    <div v-else-if="loaded" class="grid min-h-72 place-items-center rounded-3xl border border-dashed border-line-strong bg-surface/35 p-8 text-center">
        <div>
            <span class="mx-auto mb-4 grid size-11 place-items-center rounded-2xl bg-mint text-mint-ink">
                <FileText :size="18" />
            </span>
            <h2 class="text-sm font-bold">A clear page</h2>
            <p class="mt-2 text-xs text-muted">{{ query ? 'No notes match that search.' : 'Capture the first thought worth keeping.' }}</p>
        </div>
    </div>

    <div v-if="open" class="fixed inset-0 z-50 grid place-items-center bg-[#121a15]/45 p-4 backdrop-blur-sm" @keydown.esc="open = false">
        <form class="w-full max-w-lg rounded-3xl bg-surface-2 p-6 shadow-2xl sm:p-7" @submit.prevent="save">
            <div class="mb-6 flex items-center justify-between">
                <div>
                    <p class="text-[10px] font-bold uppercase tracking-[0.18em] text-muted">{{ editing ? 'Edit' : 'Quick capture' }}</p>
                    <h2 class="mt-1 text-xl font-semibold tracking-[-0.03em]">{{ editing ? 'Edit note' : 'Create a note' }}</h2>
                </div>
                <button type="button" aria-label="Close" class="grid size-9 place-items-center rounded-xl bg-subtle text-muted" @click="open = false">
                    <X :size="15" />
                </button>
            </div>

            <input
                ref="titleInput"
                v-model="draft.title"
                maxlength="120"
                placeholder="Note title"
                class="mb-3 w-full rounded-xl border border-line bg-surface px-4 py-3 text-sm font-semibold outline-none focus:border-focus" />
            <textarea
                v-model="draft.body"
                rows="7"
                maxlength="4000"
                placeholder="Write anything..."
                class="w-full resize-none rounded-xl border border-line bg-surface px-4 py-3 text-sm leading-6 outline-none focus:border-focus"></textarea>

            <p v-if="formMessage" class="mt-3 rounded-xl bg-danger-soft px-4 py-3 text-xs text-danger">{{ formMessage }}</p>

            <div class="mt-4 flex items-center justify-between gap-4">
                <select v-model="draft.tone" class="rounded-xl border border-line bg-surface px-3 py-2.5 text-xs font-semibold outline-none">
                    <option value="mint">Mint</option>
                    <option value="lilac">Lilac</option>
                    <option value="sand">Sand</option>
                    <option value="sky">Sky</option>
                </select>
                <button :disabled="pending" class="rounded-xl bg-ink px-5 py-2.5 text-xs font-bold text-on-ink disabled:opacity-60">
                    {{ pending ? 'Saving...' : 'Save note' }}
                </button>
            </div>
        </form>
    </div>

    <ConfirmDelete
        v-if="deleting"
        title="Delete this note?"
        :name="deleting.title"
        :pending="pending"
        @cancel="deleting = null"
        @confirm="remove" />
</template>

<script setup>
    import { computed, nextTick, onMounted, reactive, ref } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { FileText, Pencil, Plus, Search, Trash2, X } from 'lucide-vue-next'
    import PageHeading from '@/components/PageHeading.vue'
    import ConfirmDelete from '@/components/ConfirmDelete.vue'

    const route = useRoute()
    const router = useRouter()

    const tones = {
        mint: 'bg-mint border-mint-line',
        lilac: 'bg-lilac border-lilac-line',
        sand: 'bg-sand border-sand-line',
        sky: 'bg-sky border-sky-line',
    }

    const notes = ref([])
    const loaded = ref(false)
    const query = ref('')
    const message = ref('')
    const pending = ref(false)

    const open = ref(false)
    const editing = ref(null)
    const draft = reactive({ title: '', body: '', tone: 'mint' })
    const formMessage = ref('')
    const titleInput = ref(null)

    const deleting = ref(null)

    const visible = computed(() => {
        const q = query.value.toLowerCase()
        return notes.value.filter((note) => `${note.title} ${note.body}`.toLowerCase().includes(q))
    })

    const formatDate = (value) => new Intl.DateTimeFormat('en', { month: 'short', day: 'numeric' }).format(new Date(value))

    onMounted(async () => {
        // /notes?new opens the create dialog, e.g. from "Quick note" on the dashboard
        if (route.query.new !== undefined) {
            router.replace({ query: {} })
            openModal()
        }

        try {
            const response = await fetch('/api/notes')
            if (!response.ok) throw new Error()
            notes.value = await response.json()
        } catch {
            message.value = 'Your notes could not be loaded.'
        } finally {
            loaded.value = true
        }
    })

    async function openModal(note = null) {
        editing.value = note
        Object.assign(draft, note
            ? { title: note.title, body: note.body, tone: note.tone }
            : { title: '', body: '', tone: 'mint' })
        formMessage.value = ''
        open.value = true
        await nextTick()
        titleInput.value?.focus()
    }

    async function save() {
        if (!draft.title.trim() || !draft.body.trim()) {
            formMessage.value = 'Add a title and some text.'
            return
        }

        pending.value = true
        formMessage.value = ''

        try {
            const response = await fetch(editing.value ? `/api/notes/${editing.value.id}` : '/api/notes', {
                method: editing.value ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(draft),
            })

            if (!response.ok) {
                const problem = await response.json().catch(() => ({}))
                formMessage.value = Object.values(problem.errors ?? {})[0]?.[0] ?? 'The note could not be saved.'
                return
            }

            const saved = await response.json()

            // Newest change first, same order as the API
            notes.value = [saved, ...notes.value.filter((n) => n.id !== saved.id)]
            open.value = false
        } catch {
            formMessage.value = 'The note could not be saved.'
        } finally {
            pending.value = false
        }
    }

    async function remove() {
        const note = deleting.value
        pending.value = true
        message.value = ''

        try {
            const response = await fetch(`/api/notes/${note.id}`, { method: 'DELETE' })
            if (!response.ok && response.status !== 404) throw new Error()
            notes.value = notes.value.filter((n) => n.id !== note.id)
        } catch {
            message.value = 'The note could not be deleted.'
        } finally {
            pending.value = false
            deleting.value = null
        }
    }
</script>
