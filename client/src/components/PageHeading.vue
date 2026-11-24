<template>
    <div class="mb-7 flex flex-col justify-between gap-5 border-b border-line pb-6 sm:flex-row sm:items-end">
        <div>
            <p class="mb-2 text-[9px] font-bold uppercase tracking-[0.2em] text-accent">{{ eyebrow }}</p>
            <h1 class="text-[28px] font-semibold tracking-[-0.045em] text-ink md:text-[34px]">{{ title }}</h1>
        </div>
        <slot />
    </div>
</template>

<script setup>
    defineProps({
        eyebrow: { type: String, required: true },
        title: { type: String, required: true },
    })
</script>
