<!-- pages/admin/settings.vue — تنظیمات و تغییر لوگوی سایت توسط مدیر -->
<template>
  <div class="space-y-6 max-w-3xl">
    <div>
      <h1 class="text-2xl font-bold">تنظیمات و لوگوی سایت</h1>
      <p class="text-sm text-text-muted mt-1">
        لوگوی تصویری دلخواه خود را آپلود کنید یا متن لوگوی سایت را تغییر دهید؛ تغییر در کل سایت (هدر، فوتر و صفحات ورود) اعمال می‌شود.
      </p>
    </div>

    <div
      v-if="notice.text"
      class="rounded-lg px-4 py-3 text-sm border"
      :class="notice.ok ? 'bg-green-500/10 border-green-500/30 text-green-400' : 'bg-red-500/10 border-red-500/30 text-red-400'"
      role="status"
    >
      {{ notice.text }}
    </div>


    <form class="bg-bg-card rounded-xl border border-white/5 p-6 space-y-5" @submit.prevent="save">
      <!-- آپلود فایل تصویر لوگو -->
      <div class="space-y-2">
        <label class="block text-sm font-semibold text-text-primary">آپلود تصویر لوگو (PNG / SVG / WebP)</label>
        <div class="flex flex-wrap items-center gap-3">
          <label class="cursor-pointer inline-flex items-center gap-2 bg-bg-elevated hover:bg-white/10 border border-white/10 px-4 py-2.5 rounded-lg text-sm font-medium transition-colors">
            <span>📁 انتخاب فایل لوگو</span>
            <input
              type="file"
              accept="image/png,image/svg+xml,image/webp,image/jpeg"
              class="hidden"
              @change="onFileSelect"
            />
          </label>
          <button
            v-if="form.logoUrl"
            type="button"
            class="text-xs text-red-400 hover:text-red-300 bg-red-500/10 px-3 py-2 rounded-lg transition-colors"
            @click="form.logoUrl = ''"
          >
            حذف تصویر (استفاده از لوگوی متنی)
          </button>
        </div>
        <p class="text-xs text-text-muted">پیشنهاد: تصویر با پس‌زمینه شفاف (PNG یا SVG) و حجم زیر ۲ مگابایت.</p>
      </div>

      <!-- آدرس مستقیم URL لوگو -->
      <div class="space-y-1.5">
        <label for="logo-url" class="block text-sm font-semibold text-text-primary">یا وارد کردن لینک مستقیم لوگو (URL)</label>
        <input
          id="logo-url"
          v-model="form.logoUrl"
          type="text"
          dir="ltr"
          placeholder="https://example.com/logo.png"
          class="w-full bg-bg-elevated border border-white/10 rounded-lg px-4 py-2.5 text-sm text-text-primary placeholder:text-text-muted focus:outline-none focus:border-accent"
        />
      </div>

      <!-- تنظیم ارتفاع لوگو -->
      <div v-if="form.logoUrl" class="space-y-1.5">
        <div class="flex items-center justify-between text-sm">
          <label for="logo-height" class="font-semibold text-text-primary">ارتفاع لوگو در هدر</label>
          <span class="font-inter text-xs text-text-muted">{{ form.logoHeight }}px</span>
        </div>
        <input
          id="logo-height"
          v-model.number="form.logoHeight"
          type="range"
          min="24"
          max="56"
          class="w-full accent-accent"
        />
      </div>

      <!-- متن لوگوی پیش‌فرض -->
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 pt-2 border-t border-white/10">
        <div class="space-y-1.5">
          <label for="logo-p1" class="block text-xs text-text-secondary">بخش اول لوگوی متنی (قرمز)</label>
          <input
            id="logo-p1"
            v-model="form.logoPrimaryText"
            type="text"
            dir="ltr"
            placeholder="IRAN"
            class="w-full bg-bg-elevated border border-white/10 rounded-lg px-3.5 py-2 text-sm text-text-primary focus:outline-none focus:border-accent"
          />
        </div>
        <div class="space-y-1.5">
          <label for="logo-p2" class="block text-xs text-text-secondary">بخش دوم لوگوی متنی</label>
          <input
            id="logo-p2"
            v-model="form.logoSecondaryText"
            type="text"
            dir="ltr"
            placeholder="NETFLIX"
            class="w-full bg-bg-elevated border border-white/10 rounded-lg px-3.5 py-2 text-sm text-text-primary focus:outline-none focus:border-accent"
          />
        </div>
      </div>

      <div class="flex flex-wrap items-center justify-between gap-3 pt-3">
        <button
          type="button"
          class="text-xs text-text-secondary hover:text-text-primary bg-white/10 hover:bg-white/20 px-4 py-2.5 rounded-lg transition-colors"
          @click="resetToDefault"
        >
          بازگشت به لوگوی پیش‌فرض
        </button>

        <button
          type="submit"
          :disabled="saving"
          class="bg-accent hover:bg-accent-hover disabled:opacity-50 text-white text-sm font-bold px-6 py-2.5 rounded-lg transition-colors"
        >
          {{ saving ? 'در حال ذخیره...' : 'ذخیره تنظیمات لوگو' }}
        </button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useHead } from 'nuxt/app'
import { useSettingsStore } from '../../stores/settings'

definePageMeta({ layout: 'panel', middleware: 'admin' })
useHead({ title: 'تنظیمات و لوگو - ایران‌نتفلیکس' })

const settingsStore = useSettingsStore()
await settingsStore.loadSettings()

const form = reactive({
  logoUrl: settingsStore.logoUrl,
  logoPrimaryText: settingsStore.logoPrimaryText,
  logoSecondaryText: settingsStore.logoSecondaryText,
  logoHeight: settingsStore.logoHeight,
})

const saving = ref(false)
const notice = reactive({ ok: true, text: '' })

function flash(ok: boolean, text: string) {
  notice.ok = ok
  notice.text = text
  setTimeout(() => (notice.text = ''), 3500)
}

function onFileSelect(e: Event) {
  const input = e.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  if (file.size > 2 * 1024 * 1024) {
    flash(false, 'حجم فایل لوگو نباید بیشتر از ۲ مگابایت باشد.')
    return
  }
  const reader = new FileReader()
  reader.onload = () => {
    if (typeof reader.result === 'string') {
      form.logoUrl = reader.result
    }
  }
  reader.readAsDataURL(file)
}

async function save() {
  saving.value = true
  try {
    await settingsStore.saveSettings({ ...form })
    flash(true, 'لوگوی سایت با موفقیت به‌روزرسانی شد.')
  } catch (e: any) {
    flash(false, e?.message || 'خطا در ذخیره تنظیمات.')
  } finally {
    saving.value = false
  }
}

async function resetToDefault() {
  await settingsStore.resetLogo()
  form.logoUrl = settingsStore.logoUrl
  form.logoPrimaryText = settingsStore.logoPrimaryText
  form.logoSecondaryText = settingsStore.logoSecondaryText
  form.logoHeight = settingsStore.logoHeight
  flash(true, 'لوگو به حالت پیش‌فرض (IRANNETFLIX) بازگشت.')
}
</script>
