<template>
    <div class="fixed inset-0 z-50 grid place-items-center bg-[#121a15]/45 p-4 backdrop-blur-sm" @keydown.esc="emit('cancel')">
        <div role="alertdialog" aria-labelledby="confirm-delete-title" class="w-full max-w-sm rounded-3xl bg-surface-2 p-6 shadow-2xl sm:p-7">
            <span class="mb-5 grid size-10 place-items-center rounded-2xl bg-danger-soft text-danger">
                <Trash2 :size="16" />
            </span>
            <h2 id="confirm-delete-title" class="text-lg font-semibold tracking-[-0.03em]">{{ title }}</h2>
            <p class="mt-2 text-xs leading-5 text-muted">
                "<span class="font-semibold text-ink-soft">{{ name }}</span>" will be permanently deleted. This can't be undone.
            </p>
            <div class="mt-6 flex justify-end gap-2">
                <button ref="cancelButton" type="button" class="rounded-xl border border-line bg-surface px-4 py-2.5 text-xs font-bold text-ink-soft hover:bg-subtle" @click="emit('cancel')">
                    Cancel
                </button>
                <button type="button" :disabled="pending" class="rounded-xl bg-danger-solid px-4 py-2.5 text-xs font-bold text-white hover:bg-danger-solid-hover disabled:opacity-60" @click="emit('confirm')">
                    {{ pending ? 'Deleting...' : 'Delete' }}
                </button>
            </div>
        </div>
    </div>
</template>

<script setup>
    import { onMounted, ref } from 'vue'
    import { Trash2 } from 'lucide-vue-next'

    defineProps({
        title: { type: String, required: true },
        name: { type: String, required: true },
        pending: { type: Boolean, default: false },
    })

    const emit = defineEmits(['cancel', 'confirm'])

    const cancelButton = ref(null)

    // Cancel gets focus, so pressing Enter never deletes by accident
    onMounted(() => cancelButton.value?.focus())
</script>
