<template>
    <section class="max-w-2xl rounded-3xl border border-line bg-surface/70 p-4 shadow-[0_8px_40px_rgba(37,38,59,.035)] sm:p-6">
        <h2 class="mb-4 text-[10px] font-bold uppercase tracking-[0.18em] text-faint">Security</h2>

        <div class="rounded-xl border border-line bg-surface px-4 py-3.5">
            <div class="flex items-center gap-4">
                <span class="grid size-9 shrink-0 place-items-center rounded-xl bg-mint text-mint-ink">
                    <ShieldCheck :size="16" />
                </span>
                <div class="min-w-0 flex-1">
                    <p class="text-[13px] font-bold text-ink-soft">Two-step verification</p>
                    <p class="text-[11px] text-muted">
                        <template v-if="status === null">Loading...</template>
                        <template v-else-if="status.enabled">On. {{ status.recoveryCodesLeft }} recovery codes left.</template>
                        <template v-else>Ask for a code from an authenticator app when signing in.</template>
                    </p>
                </div>
                <span
                    v-if="status"
                    class="rounded-full px-2.5 py-1 text-[8px] font-bold uppercase tracking-wider"
                    :class="status.enabled ? 'bg-mint text-mint-ink' : 'bg-subtle text-muted'">
                    {{ status.enabled ? 'On' : 'Off' }}
                </span>
            </div>

            <!-- Off: start setup -->
            <div v-if="status && !status.enabled && step === 'idle'" class="mt-4 flex justify-end">
                <button type="button" :disabled="pending" :class="primaryButton" @click="startSetup">
                    {{ pending ? 'One moment...' : 'Set up' }}
                </button>
            </div>

            <!-- Setup: scan, then confirm with a code -->
            <form v-if="step === 'setup'" class="mt-5 border-t border-line pt-5" novalidate @submit.prevent="enable">
                <p class="text-[12px] leading-5 text-ink-soft">
                    1. Scan this QR code with your authenticator app, or enter the key by hand.
                </p>
                <div class="mt-4 flex flex-col items-center gap-4 sm:flex-row sm:items-start">
                    <img v-if="qrCode" :src="qrCode" alt="QR code for your authenticator app" class="size-40 rounded-xl border border-line bg-white p-2" />
                    <div class="min-w-0 flex-1">
                        <p class="text-[10px] font-bold uppercase tracking-[0.14em] text-faint">Key</p>
                        <p class="mt-1 select-all break-all font-mono text-[13px] font-semibold text-ink">{{ setup.sharedKey }}</p>
                    </div>
                </div>

                <label class="mt-5 block">
                    <span class="mb-2 block text-[12px] leading-5 text-ink-soft">2. Enter the 6-digit code the app shows.</span>
                    <input ref="setupInput" v-model="code" inputmode="numeric" autocomplete="one-time-code" maxlength="7" placeholder="123456" :class="inputClass" />
                </label>

                <p v-if="message" :class="errorBox">{{ message }}</p>

                <div class="mt-4 flex justify-end gap-2">
                    <button type="button" :class="secondaryButton" @click="reset">Cancel</button>
                    <button type="submit" :disabled="pending || !code.trim()" :class="primaryButton">
                        {{ pending ? 'Checking...' : 'Turn on' }}
                    </button>
                </div>
            </form>

            <!-- Recovery codes, shown once -->
            <div v-if="step === 'codes'" class="mt-5 border-t border-line pt-5">
                <p class="text-[12px] font-bold text-ink-soft">Save your recovery codes</p>
                <p class="mt-1 text-[11px] leading-5 text-muted">
                    Each code can be used once to sign in if you lose your phone. They won't be shown again.
                </p>
                <ul class="mt-4 grid grid-cols-2 gap-2 rounded-xl bg-subtle p-4 font-mono text-[12px] font-semibold text-ink">
                    <li v-for="item in recoveryCodes" :key="item">{{ item }}</li>
                </ul>
                <div class="mt-4 flex justify-end gap-2">
                    <button type="button" :class="secondaryButton" @click="copyCodes">
                        {{ copied ? 'Copied' : 'Copy' }}
                    </button>
                    <button type="button" :class="primaryButton" @click="reset">I've saved them</button>
                </div>
            </div>

            <!-- On: new recovery codes or turn off, both need a current code -->
            <div v-if="status?.enabled && step === 'idle'" class="mt-4 flex justify-end gap-2">
                <button type="button" :class="secondaryButton" @click="ask('newCodes')">New recovery codes</button>
                <button type="button" :class="dangerButton" @click="ask('disable')">Turn off</button>
            </div>

            <form v-if="step === 'newCodes' || step === 'disable'" class="mt-5 border-t border-line pt-5" novalidate @submit.prevent="confirm">
                <label class="block">
                    <span class="mb-2 block text-[12px] leading-5 text-ink-soft">
                        {{ step === 'disable'
                            ? 'Enter a code from your authenticator app to turn off two-step verification.'
                            : 'Enter a code from your authenticator app. Your old recovery codes will stop working.' }}
                    </span>
                    <input ref="confirmInput" v-model="code" inputmode="numeric" autocomplete="one-time-code" maxlength="7" placeholder="123456" :class="inputClass" />
                </label>

                <p v-if="message" :class="errorBox">{{ message }}</p>

                <div class="mt-4 flex justify-end gap-2">
                    <button type="button" :class="secondaryButton" @click="reset">Cancel</button>
                    <button type="submit" :disabled="pending || !code.trim()" :class="step === 'disable' ? dangerButton : primaryButton">
                        {{ pending ? 'Checking...' : step === 'disable' ? 'Turn off' : 'Create new codes' }}
                    </button>
                </div>
            </form>
        </div>
    </section>
</template>

<script setup>
    import { nextTick, onMounted, ref } from 'vue'
    import { ShieldCheck } from 'lucide-vue-next'
    import QRCode from 'qrcode'

    const primaryButton = 'rounded-xl bg-primary px-4 py-2.5 text-xs font-bold text-white hover:bg-primary-hover disabled:opacity-60'
    const secondaryButton = 'rounded-xl border border-line bg-surface px-4 py-2.5 text-xs font-bold text-ink-soft hover:bg-subtle'
    const dangerButton = 'rounded-xl bg-danger-solid px-4 py-2.5 text-xs font-bold text-white hover:bg-danger-solid-hover disabled:opacity-60'
    const inputClass = 'w-full max-w-[200px] rounded-xl border border-line bg-surface px-4 py-2.5 text-sm tracking-[0.2em] text-ink outline-none placeholder:text-faint focus:border-focus focus:ring-3 focus:ring-mint'
    const errorBox = 'mt-3 rounded-xl bg-danger-soft px-4 py-3 text-[11px] font-medium text-danger'

    // { enabled, recoveryCodesLeft }, null while loading
    const status = ref(null)

    // idle | setup | codes | newCodes | disable
    const step = ref('idle')

    const setup = ref({ sharedKey: '', authenticatorUri: '' })
    const qrCode = ref('')
    const recoveryCodes = ref([])
    const code = ref('')
    const message = ref('')
    const pending = ref(false)
    const copied = ref(false)

    const setupInput = ref(null)
    const confirmInput = ref(null)

    onMounted(loadStatus)

    async function loadStatus() {
        const response = await fetch('/api/auth/2fa')
        if (response.ok) {
            status.value = await response.json()
        }
    }

    function reset() {
        step.value = 'idle'
        code.value = ''
        message.value = ''
        recoveryCodes.value = []
        copied.value = false
        loadStatus()
    }

    async function startSetup() {
        const data = await post('/api/auth/2fa/setup')
        if (!data) {
            return
        }

        setup.value = data
        qrCode.value = await QRCode.toDataURL(data.authenticatorUri, { width: 320, margin: 1 })
        step.value = 'setup'
        await nextTick()
        setupInput.value?.focus()
    }

    async function enable() {
        const data = await post('/api/auth/2fa/enable', { code: code.value })
        if (data) {
            showCodes(data.recoveryCodes)
        }
    }

    async function ask(next) {
        step.value = next
        code.value = ''
        message.value = ''
        await nextTick()
        confirmInput.value?.focus()
    }

    async function confirm() {
        if (step.value === 'disable') {
            if (await post('/api/auth/2fa/disable', { code: code.value }) !== null) {
                reset()
            }
            return
        }

        const data = await post('/api/auth/2fa/recovery-codes', { code: code.value })
        if (data) {
            showCodes(data.recoveryCodes)
        }
    }

    function showCodes(codes) {
        recoveryCodes.value = codes
        code.value = ''
        message.value = ''
        step.value = 'codes'
        loadStatus()
    }

    async function copyCodes() {
        try {
            await navigator.clipboard.writeText(recoveryCodes.value.join('\n'))
            copied.value = true
        } catch {
            message.value = 'Could not copy. Select the codes and copy them by hand.'
        }
    }

    // Returns the JSON body ({} for 204), or null on failure with the error in message
    async function post(url, body) {
        pending.value = true
        message.value = ''

        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: body ? JSON.stringify(body) : undefined,
            })

            if (response.ok) {
                return response.status === 204 ? {} : await response.json()
            }

            const problem = await response.json().catch(() => ({}))
            message.value = problem.detail ?? 'Something went wrong.'
            code.value = ''
            return null
        } catch {
            message.value = 'Could not reach the server.'
            return null
        } finally {
            pending.value = false
        }
    }
</script>
