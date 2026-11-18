<template>
    <div class="grid min-h-screen bg-[#f3f5f0] lg:grid-cols-[1.05fr_.95fr]">

        <section class="relative hidden overflow-hidden bg-[#17221c] p-12 text-white lg:flex lg:flex-col">
            <div class="absolute inset-0 opacity-20 [background-image:radial-gradient(circle_at_center,rgba(255,255,255,.35)_1px,transparent_1px)] [background-size:24px_24px]"></div>
            <div class="absolute -right-24 top-24 size-96 rounded-full bg-[#6a9c79]/20 blur-3xl"></div>

            <div class="relative flex items-center gap-3">
                <span class="grid size-10 place-items-center rounded-xl bg-white text-[#17221c]">
                    <Command :size="18" :stroke-width="2.4" />
                </span>
                <span class="font-bold">Sloth OS</span>
            </div>

            <div class="relative my-auto max-w-xl">
                <p class="mb-5 text-xs font-bold uppercase tracking-[0.22em] text-[#9cb2a3]">Sloth OS</p>
                <h1 class="text-5xl font-semibold leading-[1.08] tracking-[-0.045em] xl:text-6xl">
                    Your personal <br> toolbox.
                </h1>

                <div class="mt-10 grid max-w-lg grid-cols-3 gap-3">
                    <div v-for="item in features" :key="item" class="rounded-2xl border border-white/10 bg-white/5 p-4">
                        <Check :size="14" class="mb-5 text-[#a8d4b5]" />
                        <p class="text-xs font-semibold text-white/76">{{ item }}</p>
                    </div>
                </div>
            </div>
        </section>

        <section class="flex items-center justify-center px-5 py-12 sm:px-10">
            <div class="w-full max-w-[430px]">

                <div class="mb-10 flex items-center gap-3 lg:hidden">
                    <span class="grid size-9 place-items-center rounded-xl bg-[#17221c] text-white">
                        <Command :size="16" />
                    </span>
                    <span class="font-bold">Sloth OS</span>
                </div>

                <p class="mb-2 text-xs font-bold uppercase tracking-[0.18em] text-[#789080]">
                    {{ isSignup ? 'Create your space' : 'Welcome back' }}
                </p>
                <h2 class="text-[34px] font-semibold tracking-[-0.045em] text-[#17221c]">
                    {{ isSignup ? 'Create an accout to start your workplace.' : 'Continue where you left off.' }}
                </h2>
                <p class="mt-3 text-sm leading-6 text-[#7c867f]">
                    {{ isSignup
                        ? 'You need an invite key to create an account.'
                        : 'Sign in to access your private workspace.' }}
                </p>

                <form class="mt-9 space-y-4" novalidate @submit.prevent="submit">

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
                                class="absolute right-3 top-1/2 -translate-y-1/2 rounded-lg p-2 text-[#8e9790] hover:bg-[#f1f3f0]"
                                :aria-label="showPassword ? 'Hide password' : 'Show password'"
                                @click="showPassword = !showPassword">
                                <EyeOff v-if="showPassword" :size="15" />
                                <Eye v-else :size="15" />
                            </button>
                        </span>
                        <span v-if="fieldErrors.password" :class="errorClass">{{ fieldErrors.password }}</span>
                    </label>

                    <p v-if="message" class="rounded-xl bg-[#f7e8e4] px-4 py-3 text-xs font-medium text-[#9d4d40]">{{ message }}</p>

                    <button
                        type="submit"
                        :disabled="pending"
                        class="group flex w-full items-center justify-center gap-2 rounded-xl bg-[#17221c] px-5 py-3.5 text-sm font-bold text-white shadow-[0_10px_30px_rgba(23,34,28,.16)] transition hover:bg-[#26362d] disabled:opacity-60">
                        {{ pending ? 'One moment...' : isSignup ? 'Create account' : 'Sign in' }}
                        <ArrowRight v-if="!pending" :size="15" class="transition group-hover:translate-x-0.5" />
                    </button>
                </form>

                <p class="mt-7 text-center text-xs text-[#7f8982]">
                    {{ isSignup ? 'Already have an account?' : 'Got an invite key?' }}
                    <RouterLink :to="{ name: isSignup ? 'login' : 'register' }" class="font-bold text-[#315a3f] hover:underline">
                        {{ isSignup ? 'Sign in' : 'Create your account' }}
                    </RouterLink>
                </p>
            </div>
        </section>
    </div>
</template>

<script setup>
    import { computed, onMounted, reactive, ref, watch } from 'vue'
    import { useRoute, useRouter } from 'vue-router'
    import { ArrowRight, Check, Command, Eye, EyeOff } from 'lucide-vue-next'

    const route = useRoute()
    const router = useRouter()

    const features = ['Private by default', 'Built to extend', 'One clear view']

    const labelClass = 'mb-2 block text-[11px] font-bold text-[#4c5850]'
    const inputClass = 'w-full rounded-xl border border-[#dce1dc] bg-white px-4 py-3.5 text-sm outline-none transition placeholder:text-[#b0b7b1] focus:border-[#708d78] focus:ring-4 focus:ring-[#dce9df]'
    const errorClass = 'mt-1 block text-xs text-[#b75f50]'

    const isSignup = computed(() => route.name === 'register')

    const form = reactive({ inviteKey: '', displayName: '', email: '', password: '' })
    const fieldErrors = ref({})
    const message = ref('')
    const pending = ref(false)
    const showPassword = ref(false)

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
