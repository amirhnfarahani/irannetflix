<!-- iranflix/components/DownloadSection.vue — بخش دانلود فیلم با تفکیک کامل دوبله فارسی و زیرنویس چسبیده -->
<template>
  <section class="bg-bg-card rounded-xl p-5 font-vazir" aria-label="دانلود">
    <div class="flex items-center justify-between mb-4">
      <h2 class="text-base font-bold text-text-primary flex items-center gap-2">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
          <path d="M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z" />
        </svg>
        دانلود {{ type === 'series' ? 'سریال' : 'فیلم' }}
      </h2>
      <span class="text-xs text-text-muted">{{ plan === 'premium' ? 'اشتراک ویژه' : 'اشتراک رایگان' }}</span>
    </div>

    <!-- اگر ادمین هیچ لینک دانلودی ثبت نکرده باشد، به جای نمایش لینک عبارت «به زودی» نمایش داده می‌شود -->
    <div
      v-if="!downloadGroups.length"
      class="flex flex-col items-center justify-center gap-1.5 bg-bg-elevated/70 border border-white/5 rounded-xl py-7 px-4 text-center"
    >
      <span class="text-base font-bold text-amber-300">به زودی</span>
      <p class="text-xs text-text-muted">لینک‌های دانلود این {{ type === 'series' ? 'سریال' : 'فیلم' }} به زودی قرار می‌گیرد.</p>
    </div>

    <!-- Not logged in -->
    <div
      v-else-if="!userStore.isLoggedIn"
      class="flex flex-col sm:flex-row items-center justify-between gap-3 bg-bg-elevated rounded-lg p-4"
    >
      <p class="text-sm text-text-secondary">برای دانلود ابتدا وارد حساب کاربری خود شوید.</p>
      <NuxtLink
        to="/login"
        class="bg-accent hover:bg-accent-hover text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors"
      >
        ورود
      </NuxtLink>
    </div>

    <template v-else>
      <!-- نمایش لینک‌های دانلود در باکس‌های مجزا (زیرنویس فارسی / دوبله فارسی / زبان اصلی) -->
      <div class="space-y-4">
        <div
          v-for="group in downloadGroups"
          :key="group.key"
          class="rounded-xl border overflow-hidden"
          :class="group.boxClass"
        >
          <!-- هدر متمایز هر نسخه -->
          <div
            class="flex items-center justify-between gap-2 px-4 py-2.5 border-b"
            :class="group.headerClass"
          >
            <div class="flex items-center gap-2">
              <!-- آیکون میکروفون برای دوبله -->
              <svg
                v-if="group.key === 'dubbed'"
                width="16"
                height="16"
                viewBox="0 0 24 24"
                fill="currentColor"
                class="text-amber-400 shrink-0"
                aria-hidden="true"
              >
                <path d="M12 14c1.66 0 3-1.34 3-3V5c0-1.66-1.34-3-3-3S9 3.34 9 5v6c0 1.66 1.34 3 3 3zm5.91-3c-.49 0-.9.36-.98.85C16.52 14.2 14.47 16 12 16s-4.52-1.8-4.93-4.15a.998.998 0 0 0-.98-.85c-.61 0-1.09.54-1 1.14.49 3 2.89 5.35 5.91 5.78V21c0 .55.45 1 1 1s1-.45 1-1v-3.08c3.02-.43 5.42-2.78 5.91-5.78.1-.6-.39-1.14-1-1.14z" />
              </svg>
              <!-- آیکون زیرنویس (CC) برای زیرنویس چسبیده -->
              <svg
                v-else-if="group.key === 'subbed'"
                width="16"
                height="16"
                viewBox="0 0 24 24"
                fill="currentColor"
                class="text-red-400 shrink-0"
                aria-hidden="true"
              >
                <path d="M20 4H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V6c0-1.1-.9-2-2-2zM4 12h4v2H4v-2zm10 6H4v-2h10v2zm6 0h-4v-2h4v2zm0-4H10v-2h10v2z" />
              </svg>
              <!-- آیکون ویدیو برای زبان اصلی / سایر -->
              <svg
                v-else
                width="16"
                height="16"
                viewBox="0 0 24 24"
                fill="currentColor"
                class="text-text-secondary shrink-0"
                aria-hidden="true"
              >
                <path d="M18 4l2 4h-3l-2-4h-2l2 4h-3l-2-4H8l2 4H7L5 4H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V4h-4z" />
              </svg>

              <h3 class="text-sm font-bold" :class="group.titleClass">
                {{ group.title }}
              </h3>
            </div>

            <span class="text-[11px] px-2 py-0.5 rounded-full font-semibold" :class="group.countClass">
              {{ group.items.length.toLocaleString('fa-IR') }} کیفیت
            </span>
          </div>

          <!-- لیست کیفیت‌های این نسخه -->
          <ul class="p-3 space-y-2">
            <li
              v-for="(item, idx) in group.items"
              :key="`${group.key}-${item.quality}-${idx}`"
              class="flex items-center justify-between gap-3 bg-bg-elevated rounded-lg px-4 py-3 border border-white/5"
              :class="{ 'opacity-60': item.locked }"
            >
              <div class="flex items-center gap-3 min-w-0 flex-wrap">
                <span class="font-inter font-bold text-sm text-text-primary w-12">{{ item.label }}</span>
                <span
                  v-if="item.badge"
                  class="text-[10px] font-inter font-bold bg-gold/20 text-gold rounded px-1.5 py-0.5"
                >
                  {{ item.badge }}
                </span>
                <span
                  v-if="item.customLabel"
                  class="text-[11px] rounded px-2 py-0.5 font-medium"
                  :class="group.pillClass"
                >
                  {{ item.customLabel }}
                </span>
                <span class="text-xs text-text-muted truncate">{{ item.sizeText }}</span>
              </div>

              <NuxtLink
                v-if="item.locked"
                to="/panel/subscription"
                class="text-xs font-semibold text-accent hover:text-accent-hover whitespace-nowrap"
              >
                ارتقا به اشتراک ویژه
              </NuxtLink>

              <a
                v-else
                :href="item.url"
                :download="item.filename"
                target="_blank"
                rel="noopener"
                class="inline-flex items-center gap-1.5 bg-accent hover:bg-accent-hover text-white text-xs font-bold px-4 py-2 rounded-lg transition-colors whitespace-nowrap"
                :aria-label="`دانلود ${title} با کیفیت ${item.label}`"
                @click="onDownload(item)"
              >
                <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                  <path d="M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z" />
                </svg>
                دانلود
              </a>
            </li>
          </ul>
        </div>
      </div>



      <!-- بخش دانلود فایل زیرنویس جداگانه (.vtt / .srt) -->
      <div v-if="subtitles && subtitles.length" class="mt-5 pt-4 border-t border-white/10 space-y-2.5">
        <h3 class="text-sm font-bold text-text-primary flex items-center gap-2">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" class="text-accent" aria-hidden="true">
            <path d="M20 4H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V6c0-1.1-.9-2-2-2zM4 12h4v2H4v-2zm10 6H4v-2h10v2zm6 0h-4v-2h4v2zm0-4H10v-2h10v2z" />
          </svg>
          دانلود فایل زیرنویس جداگانه
        </h3>
        <div class="flex flex-wrap gap-2">
          <a
            v-for="sub in subtitles"
            :key="`${sub.srclang}-${sub.src}`"
            :href="sub.src"
            :download="subtitleFilename(sub)"
            target="_blank"
            rel="noopener"
            class="inline-flex items-center gap-2 bg-bg-elevated hover:bg-white/10 border border-white/10 hover:border-accent text-text-primary text-xs font-semibold px-3.5 py-2 rounded-lg transition-colors"
            @click="onSubtitleDownload(sub)"
          >
            <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" class="text-accent" aria-hidden="true">
              <path d="M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z" />
            </svg>
            <span>زیرنویس {{ sub.label }}</span>
            <span class="text-[10px] font-inter uppercase text-text-muted bg-bg-card px-1.5 py-0.5 rounded">
              {{ subtitleExt(sub.src) }}
            </span>
          </a>
        </div>
      </div>

      <p v-if="lastDownloaded" class="mt-3 text-xs text-green-400" role="status">
        دانلود {{ lastDownloaded }} شروع شد.
      </p>
    </template>
  </section>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { useUserStore } from '../stores/user'

export interface DownloadSource {
  quality: string // مثلا '720'
  url: string
  sizeMB?: number // اگر ندهی از روی مدت زمان تخمین زده می‌شود
  label?: string // مثلا: دوبله فارسی یا زیرنویس چسبیده
}

export interface SubtitleDownloadItem {
  label: string
  srclang: string
  src: string
  default?: boolean
}

const props = defineProps<{
  title: string
  movieId?: number
  duration: number
  type?: 'movie' | 'series'
  videoUrl?: string
  sources?: DownloadSource[]
  subtitles?: SubtitleDownloadItem[]
}>()

const userStore = useUserStore()
const plan = computed(() => userStore.profile?.plan ?? 'free')
const lastDownloaded = ref('')

const QUALITIES: Record<string, { label: string; kbps: number; premium: boolean; badge: string }> = {
  '360': { label: '360p', kbps: 800, premium: false, badge: '' },
  '480': { label: '480p', kbps: 1400, premium: false, badge: '' },
  '720': { label: '720p', kbps: 2800, premium: false, badge: 'HD' },
  '1080': { label: '1080p', kbps: 5000, premium: true, badge: 'FHD' },
  '2160': { label: '4K', kbps: 15000, premium: true, badge: 'UHD' },
}

function formatSize(mb: number): string {
  const fmt = (n: number) => n.toLocaleString('fa-IR', { maximumFractionDigits: 1 })
  return mb >= 1024 ? `${fmt(mb / 1024)} گیگابایت` : `${fmt(Math.round(mb))} مگابایت`
}

const safeName = computed(() => props.title.replace(/[\/:*?"<>|\s]+/g, '_'))

const items = computed(() => {
  if (props.sources && props.sources.length > 0) {
    return props.sources
      .filter((s) => s.url && s.url.trim())
      .map((src) => {
        const meta = QUALITIES[src.quality] ?? {
          label: `${src.quality}p`,
          kbps: 2800,
          premium: src.quality === '1080' || src.quality === '2160',
          badge: '',
        }
        const mb = src.sizeMB && src.sizeMB > 0 ? src.sizeMB : (props.duration * 60 * meta.kbps) / 8 / 1024
        return {
          quality: src.quality,
          label: meta.label,
          badge: meta.badge,
          customLabel: src.label?.trim() || '',
          url: src.url.trim(),
          sizeText: formatSize(mb),
          filename: `${safeName.value}_${meta.label}.mp4`,
          locked: meta.premium && plan.value !== 'premium',
        }
      })
  }

  // وقتی ادمین لینک دانلودی ثبت نکرده باشد، لینک ساختگی تولید نمی‌شود تا پیام «به زودی» نمایش داده شود
  return []
})

// تفکیک لینک‌های دانلود به ۳ دسته مستقل: دوبله فارسی، زیرنویس چسبیده، و زبان اصلی/سایر
const downloadGroups = computed(() => {
  const dubbed = items.value.filter((i) => i.customLabel.includes('دوبله'))
  const subbed = items.value.filter(
    (i) => !i.customLabel.includes('دوبله') && i.customLabel.includes('زیرنویس'),
  )
  const original = items.value.filter(
    (i) => !i.customLabel.includes('دوبله') && !i.customLabel.includes('زیرنویس'),
  )

  const groups: Array<{
    key: 'dubbed' | 'subbed' | 'original'
    title: string
    boxClass: string
    headerClass: string
    titleClass: string
    countClass: string
    pillClass: string
    items: typeof items.value
  }> = []

  if (subbed.length) {
    groups.push({
      key: 'subbed',
      title: 'نسخه زیرنویس فارسی',
      boxClass: 'border-red-500/35 bg-red-500/[0.05]',
      headerClass: 'bg-red-500/10 border-red-500/25',
      titleClass: 'text-red-300',
      countClass: 'bg-red-500/20 text-red-300',
      pillClass: 'bg-red-500/15 text-red-300',
      items: subbed,
    })
  }

  if (dubbed.length) {
    groups.push({
      key: 'dubbed',
      title: 'نسخه دوبله فارسی',
      boxClass: 'border-amber-400/35 bg-amber-400/[0.05]',
      headerClass: 'bg-amber-400/10 border-amber-400/25',
      titleClass: 'text-amber-300',
      countClass: 'bg-amber-400/20 text-amber-300',
      pillClass: 'bg-amber-400/15 text-amber-300',
      items: dubbed,
    })
  }

  if (original.length) {
    groups.push({
      key: 'original',
      title: dubbed.length || subbed.length ? 'نسخه زبان اصلی / سایر لینک‌ها' : 'لینک‌های دانلود',
      boxClass: 'border-white/10 bg-bg-elevated/30',
      headerClass: 'bg-white/5 border-white/10',
      titleClass: 'text-text-primary',
      countClass: 'bg-white/10 text-text-secondary',
      pillClass: 'bg-white/10 text-text-secondary',
      items: original,
    })
  }

  return groups
})

function subtitleExt(src: string): string {
  const m = src.split('?')[0].match(/\.([a-zA-Z0-9]+)$/)
  return (m?.[1] || 'vtt').toLowerCase()
}

function subtitleFilename(sub: SubtitleDownloadItem): string {
  return `${safeName.value}_${sub.srclang || 'sub'}.${subtitleExt(sub.src)}`
}

function onDownload(item: { label: string; customLabel?: string }) {
  const detail = item.customLabel ? `${item.label} (${item.customLabel})` : item.label
  lastDownloaded.value = `با کیفیت ${detail}`
  if (props.movieId != null) userStore.addDownload(props.movieId, detail)
}

function onSubtitleDownload(sub: SubtitleDownloadItem) {
  lastDownloaded.value = `زیرنویس ${sub.label}`
  if (props.movieId != null) userStore.addDownload(props.movieId, `زیرنویس ${sub.label}`)
}
</script>
