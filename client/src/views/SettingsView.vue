<template>
    <PageHeading
        eyebrow="System"
        title="Settings" />

    <section class="max-w-2xl rounded-3xl border border-line bg-surface/70 p-4 shadow-[0_8px_40px_rgba(37,38,59,.035)] sm:p-6">
        <h2 class="mb-4 text-[10px] font-bold uppercase tracking-[0.18em] text-faint">Tools</h2>

        <div class="space-y-2">
            <div
                v-for="tool in tools"
                :key="tool.id"
                class="flex items-center gap-4 rounded-xl border border-line bg-surface px-4 py-3.5">
                <span class="grid size-9 shrink-0 place-items-center rounded-xl bg-mint text-mint-ink">
                    <component :is="tool.icon" :size="16" />
                </span>
                <div class="min-w-0 flex-1">
                    <p class="text-[13px] font-bold text-ink-soft">{{ tool.label }}</p>
                    <p class="text-[11px] text-muted">{{ tool.description }}</p>
                </div>
                <button
                    type="button"
                    role="switch"
                    :aria-checked="store.isEnabled(tool.id)"
                    :aria-label="`Show ${tool.label} in sidebar`"
                    class="relative h-6 w-11 shrink-0 rounded-full transition"
                    :class="store.isEnabled(tool.id) ? 'bg-check' : 'bg-line-strong'"
                    @click="store.toggle(tool.id)">
                    <span
                        class="absolute left-0.5 top-0.5 size-5 rounded-full bg-white shadow-sm transition"
                        :class="store.isEnabled(tool.id) ? 'translate-x-5' : 'translate-x-0'"></span>
                </button>
            </div>
        </div>
    </section>

    <TwoFactorSettings class="mt-4" />
</template>

<script setup>
    import PageHeading from '@/components/PageHeading.vue'
    import TwoFactorSettings from '@/components/TwoFactorSettings.vue'
    import { tools, useToolsStore } from '@/stores/tools'

    const store = useToolsStore()
</script>
