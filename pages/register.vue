<!-- iranflix/pages/register.vue -->
<template>
  <div class="min-h-screen flex">
    <!-- Left: Form panel -->
    <div class="flex-1 flex items-center justify-center px-6 py-12 bg-bg-primary">
      <div class="w-full max-w-sm">
        <NuxtLink to="/" class="flex items-center gap-1 mb-10">
          <AppLogo />
        </NuxtLink>

        <h1 class="text-2xl font-vazir font-bold text-text-primary mb-2">ایجاد حساب کاربری</h1>
        <p class="text-text-muted text-sm font-vazir mb-8">
          قبلاً ثبت‌نام کرده‌اید؟
          <NuxtLink to="/login" class="text-accent hover:text-accent-hover transition-colors">وارد شوید</NuxtLink>
        </p>

        <!-- Plan selector -->
        <div class="grid grid-cols-2 gap-3 mb-6">
          <button
            v-for="plan in plans"
            :key="plan.id"
            :class="[
              'rounded-xl border p-4 text-start transition-all',
              selectedPlan === plan.id
                ? 'border-accent bg-accent/10'
                : 'border-white/10 hover:border-white/30'
            ]"
            @click="selectedPlan = plan.id"
          >
            <div class="flex items-center justify-between mb-1">
              <span class="text-xs font-vazir font-bold text-text-secondary">{{ plan.name }}</span>
              <div v-if="plan.badge" class="bg-gold text-black text-[10px] font-bold px-1.5 py-0.5 rounded font-inter">
                {{ plan.badge }}
              </div>
            </div>
            <p class="text-lg font-inter font-bold text-text-primary">{{ plan.price }}</p>
            <p class="text-xs text-text-muted font-vazir mt-1">{{ plan.desc }}</p>
          </button>
        </div>

        <div v-if="error" class="bg-red-500/10 border border-red-500/30 rounded-lg px-4 py-3 mb-5 text-red-400 text-sm font-vazir">
          {{ error }}
        </div>

        <div class="space-y-4">
          <div>
            <label for="name" class="block text-sm font-vazir text-text-secondary mb-1.5">نام و نام‌خانوادگی</label>
            <input
              id="name"
              v-model="form.name"
              type="text"
              placeholder="نام خود را وارد کنید"
              class="w-full bg-bg-elevated border border-white/10 rounded-lg px-4 py-3 text-sm text-text-primary placeholder:text-text-muted font-vazir focus:outline-none focus:border-accent focus:ring-1 focus:ring-accent transition-colors"
              autocomplete="name"
            />
          </div>

          <div>
            <label for="email" class="block text-sm font-vazir text-text-secondary mb-1.5">ایمیل</label>
            <input
              id="email"
              v-model="form.email"
              type="email"
              placeholder="example@email.com"
              class="w-full bg-bg-elevated border border-white/10 rounded-lg px-4 py-3 text-sm text-text-primary placeholder:text-text-muted font-inter focus:outline-none focus:border-accent focus:ring-1 focus:ring-accent transition-colors"
              autocomplete="email"
            />
          </div>

          <div>
            <label for="password" class="block text-sm font-vazir text-text-secondary mb-1.5">رمز عبور</label>
            <input
              id="password"
              v-model="form.password"
              type="password"
              placeholder="حداقل ۸ کاراکتر"
              class="w-full bg-bg-elevated border border-white/10 rounded-lg px-4 py-3 text-sm text-text-primary placeholder:text-text-muted font-vazir focus:outline-none focus:border-accent focus:ring-1 focus:ring-accent transition-colors"
              autocomplete="new-password"
            />
            <!-- Strength indicator -->
            <div class="flex gap-1 mt-2">
              <div
                v-for="n in 4"
                :key="n"
                :class="[
                  'h-1 flex-1 rounded-full transition-colors duration-300',
                  strength >= n ? strengthColor : 'bg-white/10'
                ]"
              ></div>
            </div>
          </div>

          <label class="flex items-start gap-2 cursor-pointer text-text-muted text-sm font-vazir">
            <input type="checkbox" v-model="form.terms" class="accent-accent mt-0.5 shrink-0" />
            <span>
              با
              <a href="#" class="text-accent hover:underline">شرایط استفاده</a>
              و
              <a href="#" class="text-accent hover:underline">حریم خصوصی</a>
              موافقم
            </span>
          </label>

          <button
            class="w-full bg-accent hover:bg-accent-hover text-white font-vazir font-bold py-3 rounded-lg transition-colors disabled:opacity-60 disabled:cursor-not-allowed"
            :disabled="loading || !form.terms"
            @click="submit"
          >
            <span v-if="loading">در حال ثبت‌نام...</span>
            <span v-else>ایجاد حساب رایگان</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Right: Movie collage -->
    <div class="hidden lg:grid flex-1 grid-cols-3 gap-1 overflow-hidden max-h-screen" aria-hidden="true">
      <div v-for="n in 12" :key="n" class="overflow-hidden" :class="n % 4 === 0 ? 'col-span-2' : ''">
        <img
          :src="`https://picsum.photos/300/450?random=${n + 30}`"
          alt=""
          class="w-full h-full object-cover opacity-60 hover:opacity-80 transition-opacity"
          loading="lazy"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useUserStore } from '../stores/user'
import { useRouter } from 'vue-router'
import { reactive ,ref , computed} from 'vue'

const userStore = useUserStore()
const router = useRouter()

const form = reactive({ name: '', email: '', password: '', terms: false })
const loading = ref(false)
const error = ref('')
const selectedPlan = ref('free')

const plans = [
  { id: 'free', name: 'رایگان', price: '۰ تومان', desc: 'تماشا با آگهی', badge: null },
  { id: 'premium', name: 'ویژه', price: '۱۴۹,۰۰۰', desc: 'کیفیت ۴K، بدون آگهی', badge: 'VIP' },
]

const strength = computed(() => {
  const p = form.password
  let s = 0
  if (p.length >= 8) s++
  if (/[A-Z]/.test(p)) s++
  if (/[0-9]/.test(p)) s++
  if (/[^A-Za-z0-9]/.test(p)) s++
  return s
})

const strengthColor = computed(() => {
  if (strength.value <= 1) return 'bg-red-500'
  if (strength.value === 2) return 'bg-yellow-500'
  if (strength.value === 3) return 'bg-blue-500'
  return 'bg-green-500'
})

async function submit() {
  error.value = ''
  if (!form.name || !form.email || !form.password) {
    error.value = 'لطفاً تمام فیلدها را پر کنید.'
    return
  }
  if (form.password.length < 8) {
    error.value = 'رمز عبور باید حداقل ۸ کاراکتر باشد.'
    return
  }
  loading.value = true
  try {
    const res = await userStore.register({
      name: form.name,
      email: form.email,
      password: form.password,
      plan: selectedPlan.value === 'premium' ? 'premium' : 'free',
    })
    if (!res.ok) {
      error.value = res.error ?? 'ثبت‌نام ناموفق بود.'
      return
    }
    router.push('/panel')
  } finally {
    loading.value = false
  }
}

</script>
