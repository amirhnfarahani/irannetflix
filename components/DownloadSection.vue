<!-- iranflix/components/DownloadSection.vue -->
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

    <!-- Not logged in -->
    <div
      v-if="!userStore.isLoggedIn"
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
      <ul v-if="items.length" class="space-y-2">
        <li
          v-for="item in items"
          :key="`${item.quality}-${item.customLabel}`"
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
              class="text-[11px] bg-white/10 text-text-secondary rounded px-2 py-0.5"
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

      <p v-else class="text-sm text-text-muted bg-bg-elevated rounded-lg p-4 text-center">
        لینک دانلودی برای این عنوان ثبت نشده است.
      </p>

      <!-- بخش دانلود زیرنویس -->
      <div v-if="subtitles && subtitles.length" class="mt-5 pt-4 border-t border-white/10 space-y-2.5">
        <h3 class="text-sm font-bold text-text-primary flex items-center gap-2">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" class="text-accent" aria-hidden="true">
            <path d="M20 4H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V6c0-1.1-.9-2-2-2zM4 12h4v2H4v-2zm10 6H4v-2h10v2zm6 0h-4v-2h4v2zm0-4H10v-2h10v2z" />
          </svg>
          دانلود زیرنویس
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

  if (!props.videoUrl) return []

  return Object.entries(QUALITIES).map(([quality, meta]) => {
    const mb = (props.duration * 60 * meta.kbps) / 8 / 1024
    return {
      quality,
      label: meta.label,
      badge: meta.badge,
      customLabel: '',
      url: props.videoUrl!,
      sizeText: formatSize(mb),
      filename: `${safeName.value}_${meta.label}.mp4`,
      locked: meta.premium && plan.value !== 'premium',
    }
  })
})

function subtitleExt(src: string): string {
  const m = src.split('?')[0].match(/\.([a-zA-Z0-9]+)$/)
  return (m?.[1] || 'vtt').toLowerCase()
}

function subtitleFilename(sub: SubtitleDownloadItem): string {
  return `${safeName.value}_${sub.srclang || 'sub'}.${subtitleExt(sub.src)}`
}

function onDownload(item: { label: string }) {
  lastDownloaded.value = `با کیفیت ${item.label}`
  if (props.movieId != null) userStore.addDownload(props.movieId, item.label)
}

function onSubtitleDownload(sub: SubtitleDownloadItem) {
  lastDownloaded.value = `زیرنویس ${sub.label}`
  if (props.movieId != null) userStore.addDownload(props.movieId, `زیرنویس ${sub.label}`)
}
</script>
