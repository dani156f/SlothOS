<template>
    <main class="desktop-wallpaper relative grid min-h-dvh place-items-center overflow-hidden px-4 py-12">

        <div class="absolute left-5 top-5 flex items-center gap-2.5 text-white">
            <span class="grid size-8 place-items-center rounded-[10px] border border-white/15 bg-white/10 backdrop-blur-xl">
                <Grid2X2 :size="14" />
            </span>
            <div>
                <p class="text-[11px] font-bold tracking-[0.05em]">Sloth OS</p>
                <p class="text-[8px] text-white/35">Personal Toolbox</p>
            </div>
        </div>

        <section class="relative z-10 w-full max-w-[900px] overflow-hidden rounded-[28px] border border-white/10 bg-surface-2 shadow-[0_24px_60px_rgba(0,0,0,.35)] lg:grid lg:grid-cols-[.88fr_1.12fr]">
            <div class="relative hidden overflow-hidden bg-gradient-to-br from-[#E4672E] via-[#A94B24] to-[#25272B] p-9 text-white lg:flex lg:flex-col">
                <div class="absolute -right-20 -top-20 size-64 rounded-full border-[44px] border-white/5"></div>
                

                <div class="relative flex items-center gap-2">
                    <span class="grid size-8 place-items-center rounded-[10px] bg-white/12">
                        <LockKeyhole :size="14" />
                    </span>
                    <span class="text-[10px] font-bold uppercase tracking-[0.16em] text-white/60">Locked workspace</span>
                </div>

                <div class="relative my-auto">
                    <p class="text-[10px] font-bold uppercase tracking-[0.22em] text-[#F2B57A]">Sloth OS</p>
                    <h1 class="mt-4 text-4xl font-semibold leading-[1.1] tracking-[-0.05em]">
                        Your personal <br> toolbox.
                    </h1>
                </div>
            </div>

            <div class="p-6 sm:p-9 lg:p-11">
                <div class="mb-8 flex items-start justify-between gap-4">
                    <div>
                        <template v-if="twoFactor">
                            <p class="text-[9px] font-bold uppercase tracking-[0.18em] text-accent">Two-step verification</p>
                            <h2 class="mt-2 text-2xl font-semibold tracking-[-0.04em] text-ink">Enter your code.</h2>
                            <p class="mt-2 text-[12px] leading-5 text-muted">
                                {{ useRecovery
                                    ? 'Enter one of the recovery codes you saved when you set up two-step verification.'
                                    : 'Open your authenticator app and enter the 6-digit code for Sloth OS.' }}
                            </p>
                        </template>
                        <template v-else>
                            <p class="text-[9px] font-bold uppercase tracking-[0.18em] text-accent">
                                {{ isSignup ? 'Create your space' : 'Welcome back' }}
                            </p>
                            <h2 class="mt-2 text-2xl font-semibold tracking-[-0.04em] text-ink">
                                {{ isSignup ? 'Create an accout to start your workplace.' : 'Continue where you left off.' }}
                            </h2>
                            <p class="mt-2 text-[12px] leading-5 text-muted">
                                {{ isSignup
                                    ? 'You need an invite key to create an account.'
                                    : 'Sign in to access your private workspace.' }}
                            </p>
                        </template>
                    </div>
                    <span class="grid size-10 shrink-0 place-items-center rounded-[14px] bg-mint text-primary lg:hidden">
                        <LockKeyhole :size="17" />
                    </span>
                </div>

                <form v-if="twoFactor" class="space-y-4" novalidate @submit.prevent="submitCode">
                    <label class="block">
                        <span :class="labelClass">{{ useRecovery ? 'Recovery code' : 'Authentication code' }}</span>
                        <input
                            ref="codeInput"
                            v-model="code"
                            :inputmode="useRecovery ? 'text' : 'numeric'"
                            autocomplete="one-time-code"
                            spellcheck="false"
                            :maxlength="useRecovery ? 32 : 7"
                            :class="[inputClass, 'tracking-[0.2em]']"
                            :placeholder="useRecovery ? 'xxxxx-xxxxx' : '123456'" />
                    </label>

                    <p v-if="message" class="rounded-xl bg-danger-soft px-4 py-3 text-[11px] font-medium text-danger">{{ message }}</p>

                    <button
                        type="submit"
                        :disabled="pending || !code.trim()"
                        class="group flex w-full items-center justify-center gap-2 rounded-xl bg-primary px-5 py-3.5 text-sm font-bold text-white shadow-[0_12px_28px_rgba(228,103,46,.25)] transition hover:bg-primary-hover disabled:opacity-60">
                        {{ pending ? 'One moment...' : 'Verify' }}
                        <ArrowRight v-if="!pending" :size="15" class="transition group-hover:translate-x-0.5" />
                    </button>

                    <div class="flex items-center justify-between pt-2 text-[11px]">
                        <button type="button" class="font-bold text-accent hover:underline" @click="toggleRecovery">
                            {{ useRecovery ? 'Use authenticator app' : 'Use a recovery code' }}
                        </button>
                        <button type="button" class="font-semibold text-muted hover:text-ink" @click="cancelTwoFactor">
                            Back to sign in
                        </button>
                    </div>
                </form>

                <form v-else class="space-y-4" novalidate @submit.prevent="submit">

                    <template v-if="isSignup">
                        <label class="block">
                            <span :class="labelClass">Invite key</span>
                            <input v-model="form.inviteKey" autocomplete="off" spellcheck="false" :class="inputClass" placeholder="Paste your invite key" />
                            <span v-if="fieldErrors.inviteKey" :class="errorClass">{{ fieldErrors.inviteKey }}</span>
                        </label>

                        <label class="block">
                            <span :class="labelClass">Your name</span>
                            <input v-model="form.displayName" autocomplete="name" :class="inputClass" placeholder="Alex Morgan" />
                            <span v-if="fieldErrors.displayName" :class="errorClass">{{ fieldErrors.displayName }}</span>
                        </label>
                    </template>

                    <label class="block">
                        <span :class="labelClass">Email address</span>
                        <input v-model="form.email" type="email" autocomplete="email" :class="inputClass" placeholder="you@example.com" />
                        <span v-if="fieldErrors.email" :class="errorClass">{{ fieldErrors.email }}</span>
                    </label>

                    <label class="block">
                        <span :class="labelClass">Password</span>
                        <span class="relative block">
                            <input
                                v-model="form.password"
                                :type="showPassword ? 'text' : 'password'"
                                :autocomplete="isSignup ? 'new-password' : 'current-password'"
                                :class="[inputClass, 'pr-12']"
                                :placeholder="isSignup ? 'At least 12 characters' : 'Your password'" />
                            <button
                                type="button"
                                class="absolute right-3 top-1/2 -translate-y-1/2 rounded-lg p-2 text-muted hover:bg-subtle"
                                :aria-label="showPassword ? 'Hide password' : 'Show password'"
                                @click="showPassword = !showPassword">
                                <EyeOff v-if="showPassword" :size="15" />
                                <Eye v-else :size="15" />
                            </button>
                        </span>
                        <span v-if="fieldErrors.password" :class="errorClass">{{ fieldErrors.password }}</span>
                    </label>

                    <p v-if="message" class="rounded-xl bg-danger-soft px-4 py-3 text-[11px] font-medium text-danger">{{ message }}</p>

                    <button
                        type="submit"
                        :disabled="pending"
                        class="group flex w-full items-center justify-center gap-2 rounded-xl bg-primary px-5 py-3.5 text-sm font-bold text-white shadow-[0_12px_28px_rgba(228,103,46,.25)] transition hover:bg-primary-hover disabled:opacity-60">
                        {{ pending ? 'One moment...' : isSignup ? 'Create account' : 'Sign in' }}
                        <ArrowRight v-if="!pending" :size="15" class="transition group-hover:translate-x-0.5" />
                    </button>
                </form>

                <p v-if="!twoFactor" class="mt-6 text-center text-[11px] text-muted">
                    {{ isSignup ? 'Already have an account?' : 'Got an invite key?' }}
                    <RouterLink :to="{ name: isSignup ? 'login' : 'register' }" class="font-bold text-accent hover:underline">
                        {{ isSignup ? 'Sign in' : 'Create your account' }}
                    </RouterLink>
                </p>
            </div>
        </section>
    </main>
</template>

<script setup>
    import { computed, nextTick, onMounted, reactive, ref, watch } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { ArrowRight, Check, Eye, EyeOff, Grid2X2, LockKeyhole } from 'lucide-vue-next'

    const route = useRoute()
    const router = useRouter()

    const labelClass = 'mb-2 block text-[10px] font-bold text-ink-soft'
    const inputClass = 'w-full rounded-xl border border-line-strong/60 bg-subtle px-4 py-3 text-sm text-ink outline-none transition placeholder:text-faint focus:border-focus focus:bg-surface focus:ring-3 focus:ring-mint'
    const errorClass = 'mt-1.5 block text-[10px] text-danger'

    const isSignup = computed(() => route.name === 'register')

    const form = reactive({ inviteKey: '', displayName: '', email: '', password: '' })
    const fieldErrors = ref({})
    const message = ref('')
    const pending = ref(false)
    const showPassword = ref(false)

    // Second login step, shown when the account has two-step verification on
    const twoFactor = ref(false)
    const useRecovery = ref(false)
    const code = ref('')
    const codeInput = ref(null)

    // Invite links can prefill the key: /register?invite=...
    if (typeof route.query.invite === 'string') {
        form.inviteKey = route.query.invite
    }

    watch(isSignup, () => {
        fieldErrors.value = {}
        message.value = ''
    })

    onMounted(async () => {
        const response = await fetch('/api/auth/me')
        if (response.ok) {
            router.replace('/')
        }
    })

    async function submit() {
        pending.value = true
        fieldErrors.value = {}
        message.value = ''

        const body = isSignup.value
            ? form
            : { email: form.email, password: form.password }

        try {
            const response = await fetch(`/api/auth/${isSignup.value ? 'register' : 'login'}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body),
            })

            if (response.ok) {
                const result = await response.json()
                if (result.requiresTwoFactor) {
                    showCodeStep()
                    return
                }
                router.push('/')
                return
            }

            showErrors(await response.json().catch(() => ({})))
        } catch {
            message.value = 'Could not reach the server.'
        } finally {
            pending.value = false
        }
    }

    async function showCodeStep() {
        twoFactor.value = true
        useRecovery.value = false
        code.value = ''
        await nextTick()
        codeInput.value?.focus()
    }

    async function toggleRecovery() {
        useRecovery.value = !useRecovery.value
        code.value = ''
        message.value = ''
        await nextTick()
        codeInput.value?.focus()
    }

    function cancelTwoFactor() {
        twoFactor.value = false
        form.password = ''
        message.value = ''
    }

    async function submitCode() {
        pending.value = true
        message.value = ''

        try {
            const response = await fetch(`/api/auth/login/${useRecovery.value ? 'recovery' : '2fa'}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ code: code.value }),
            })

            if (response.ok) {
                router.push('/')
                return
            }

            const problem = await response.json().catch(() => ({}))
            message.value = problem.detail ?? 'Something went wrong.'
            code.value = ''
            await nextTick()
            codeInput.value?.focus()
        } catch {
            message.value = 'Could not reach the server.'
        } finally {
            pending.value = false
        }
    }

    // Maps ASP.NET error keys (e.g. "Email", "PasswordTooShort", "DuplicateUserName") to form fields
    function showErrors(problem) {
        const fieldFor = (key) => {
            const k = key.toLowerCase()
            if (k.includes('invite')) return 'inviteKey'
            if (k.includes('password')) return 'password'
            if (k.includes('email') || k.includes('username')) return 'email'
            if (k.includes('displayname')) return 'displayName'
            return null
        }

        const errors = {}
        const other = []

        for (const [key, messages] of Object.entries(problem.errors ?? {})) {
            const field = fieldFor(key)
            if (field && !errors[field]) {
                errors[field] = messages[0]
            } else if (!field) {
                other.push(messages[0])
            }
        }

        fieldErrors.value = errors
        message.value = problem.detail ?? other[0] ?? (Object.keys(errors).length ? '' : 'Something went wrong.')
    }
</script>
