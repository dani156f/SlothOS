<template>
    <div class="mb-8 flex flex-col justify-between gap-5 sm:flex-row sm:items-end">
        <div>
            <p class="mb-2 text-[10px] font-bold uppercase tracking-[0.2em] text-muted">{{ eyebrow }}</p>
            <h1 class="text-[30px] font-semibold tracking-[-0.045em] text-ink md:text-[38px]">{{ title }}</h1>
            <p class="mt-2 max-w-xl text-[13px] leading-6 text-muted">{{ description }}</p>
        </div>
        <slot />
    </div>
</template>

<script setup>
    defineProps({
        eyebrow: { type: String, required: true },
        title: { type: String, required: true },
        description: { type: String, required: true },
    })
</script>
