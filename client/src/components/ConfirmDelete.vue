<template>
    <div class="fixed inset-0 z-50 grid place-items-center bg-[#121a15]/45 p-4 backdrop-blur-sm" @keydown.esc="emit('cancel')">
        <div role="alertdialog" aria-labelledby="confirm-delete-title" class="w-full max-w-sm rounded-3xl bg-[#f8f9f6] p-6 shadow-2xl sm:p-7">
            <span class="mb-5 grid size-10 place-items-center rounded-2xl bg-[#f2e3df] text-[#9a574b]">
                <Trash2 :size="16" />
            </span>
            <h2 id="confirm-delete-title" class="text-lg font-semibold tracking-[-0.03em]">{{ title }}</h2>
            <p class="mt-2 text-xs leading-5 text-[#7b867f]">
                "<span class="font-semibold text-[#3d4941]">{{ name }}</span>" will be permanently deleted. This can't be undone.
            </p>
            <div class="mt-6 flex justify-end gap-2">
                <button ref="cancelButton" type="button" class="rounded-xl border border-[#dce1dc] bg-white px-4 py-2.5 text-xs font-bold text-[#4b5850] hover:bg-[#f1f3f0]" @click="emit('cancel')">
                    Cancel
                </button>
                <button type="button" :disabled="pending" class="rounded-xl bg-[#9a4a3e] px-4 py-2.5 text-xs font-bold text-white hover:bg-[#843e33] disabled:opacity-60" @click="emit('confirm')">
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
