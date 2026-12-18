<!-- iranflix/components/SeriesEpisodes.vue — آکاردئون روان فصل‌ها و قسمت‌های سریال با پخش و دانلود تفکیک‌شده هر قسمت -->
<template>
  <section class="bg-bg-card rounded-xl p-5 font-vazir border border-white/5" aria-label="فصل‌ها و قسمت‌های سریال">
    <div class="flex flex-wrap items-center justify-between gap-3 mb-5">
      <div>
        <h2 class="text-lg font-bold text-text-primary flex items-center gap-2">
          <span>📺</span>
          فصل‌ها و قسمت‌ها
        </h2>
        <p class="text-xs text-text-muted mt-1">
          {{ seasonsData.length.toLocaleString('fa-IR') }} فصل · {{ totalEpisodesCount.toLocaleString('fa-IR') }} قسمت
        </p>
      </div>

      <div class="flex items-center gap-3">
        <span class="text-xs text-text-muted hidden sm:inline">
          {{ plan === 'premium' ? 'اشتراک ویژه (تا 4K)' : 'اشتراک رایگان (تا 720p)' }}
        </span>
        <button
          v-if="seasonsData.length > 1"
          type="button"
          class="text-xs font-semibold text-text-secondary hover:text-accent bg-bg-elevated border border-white/10 px-3 py-1.5 rounded-lg transition-colors"
          @click="toggleAllSeasons"
        >
          {{ allSeasonsOpen ? 'بستن همه فصل‌ها' : 'باز کردن همه فصل‌ها' }}
        </button>
      </div>
    </div>

    <!-- لیست آکاردئونی فصل‌ها -->
    <div class="space-y-3">
      <div
        v-for="season in seasonsData"
        :key="season.seasonNumber"
        class="rounded-xl border transition-colors overflow-hidden"
        :class="
          isSeasonOpen(season.seasonNumber)
            ? 'border-accent/40 bg-bg-elevated/50'
            : 'border-white/10 bg-bg-elevated/30 hover:border-white/20'
        "
      >
        <!-- هدر آکاردئون فصل -->
        <button
          type="button"
          class="w-full flex items-center justify-between gap-3 px-4 py-3.5 text-start transition-colors hover:bg-white/5"
          :aria-expanded="isSeasonOpen(season.seasonNumber)"
          @click="toggleSeason(season.seasonNumber)"
        >
          <div class="flex items-center gap-3 min-w-0">
            <span
              class="w-8 h-8 rounded-lg flex items-center justify-center text-xs font-bold shrink-0 transition-colors"
              :class="
                isSeasonOpen(season.seasonNumber)
                  ? 'bg-accent text-white'
                  : 'bg-bg-card text-text-secondary border border-white/10'
              "
            >
              {{ season.seasonNumber.toLocaleString('fa-IR') }}
            </span>
            <div class="min-w-0">
              <span class="text-sm font-bold text-text-primary block truncate">
                {{ season.title || `فصل ${season.seasonNumber.toLocaleString('fa-IR')}` }}
              </span>
              <span class="text-xs text-text-muted">
                {{ season.episodes.length.toLocaleString('fa-IR') }} قسمت
              </span>
            </div>
          </div>

          <svg
            width="20"
            height="20"
            viewBox="0 0 24 24"
            fill="currentColor"
            aria-hidden="true"
            class="text-text-secondary shrink-0 transition-transform duration-300 ease-out"
            :class="{ 'rotate-180 text-accent': isSeasonOpen(season.seasonNumber) }"
          >
            <path d="M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6z" />
          </svg>
        </button>

        <!-- بدنه آکاردئون فصل با انیمیشن روان CSS Grid -->
        <div
          class="accordion-grid"
          :class="isSeasonOpen(season.seasonNumber) ? 'accordion-open' : 'accordion-closed'"
        >
          <div class="accordion-inner">
            <ul class="p-3 pt-1 space-y-2.5 border-t border-white/10">
              <li
                v-for="ep in season.episodes"
                :key="`${season.seasonNumber}-${ep.number}`"
                class="bg-bg-card rounded-xl border transition-colors overflow-hidden"
                :class="
                  isActive(season.seasonNumber, ep.number)
                    ? 'border-accent'
                    : 'border-white/5 hover:border-white/20'
                "
              >
                <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 p-3.5">
                  <div class="flex items-start gap-3 min-w-0">
                    <span
                      class="w-8 h-8 rounded-lg flex items-center justify-center text-xs font-bold shrink-0"
                      :class="
                        isActive(season.seasonNumber, ep.number)
                          ? 'bg-accent text-white'
                          : 'bg-bg-elevated text-text-primary border border-white/10'
                      "
                    >
                      {{ ep.number.toLocaleString('fa-IR') }}
                    </span>

                    <div class="min-w-0">
                      <div class="flex flex-wrap items-center gap-2">
                        <h3 class="text-sm font-bold text-text-primary truncate">{{ ep.title }}</h3>
                        <span
                          v-if="isActive(season.seasonNumber, ep.number)"
                          class="text-[11px] bg-accent/20 text-accent font-semibold px-2 py-0.5 rounded"
                        >
                          در حال پخش
                        </span>
                      </div>
                      <p class="text-xs text-text-muted mt-0.5">
                        فصل {{ season.seasonNumber.toLocaleString('fa-IR') }} · قسمت {{ ep.number.toLocaleString('fa-IR') }}
                        <template v-if="ep.duration"> · {{ ep.duration.toLocaleString('fa-IR') }} دقیقه</template>
                      </p>
                      <p v-if="ep.synopsis" class="text-xs text-text-secondary mt-1 line-clamp-2">{{ ep.synopsis }}</p>
                    </div>
                  </div>

                  <div class="flex items-center gap-2 shrink-0">
                    <button
                      type="button"
                      class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-bold bg-accent hover:bg-accent-hover text-white transition-colors"
                      @click="playEpisode(season.seasonNumber, ep)"
                    >
                      <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                        <path d="M8 5v14l11-7z" />
                      </svg>
                      پخش
                    </button>

                    <button
                      type="button"
                      class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-semibold bg-bg-elevated hover:bg-white/10 border border-white/10 text-text-primary transition-colors"
                      :aria-expanded="isDownloadOpen(season.seasonNumber, ep.number)"
                      @click="toggleDownload(season.seasonNumber, ep.number)"
                    >
                      <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                        <path d="M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z" />
                      </svg>
                      دانلود
                      <svg
                        width="14"
                        height="14"
                        viewBox="0 0 24 24"
                        fill="currentColor"
                        aria-hidden="true"
                        class="transition-transform duration-300"
                        :class="{ 'rotate-180': isDownloadOpen(season.seasonNumber, ep.number) }"
                      >
                        <path d="M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6z" />
                      </svg>
                    </button>
                  </div>
                </div>

                <!-- آکاردئون داخلی لینک‌های دانلود این قسمت -->
                <div
                  class="accordion-grid"
                  :class="isDownloadOpen(season.seasonNumber, ep.number) ? 'accordion-open' : 'accordion-closed'"
                >
                  <div class="accordion-inner">
                    <div class="border-t border-white/10 bg-bg-elevated/60 px-4 py-3 space-y-3">
                      <div
                        v-if="!getEpisodeDownloadGroups(season.seasonNumber, ep).length"
                        class="py-3 text-center"
                      >
                        <span class="text-sm font-bold text-amber-300">به زودی</span>
                        <p class="text-[11px] text-text-muted mt-0.5">لینک‌های دانلود این قسمت به زودی قرار می‌گیرد.</p>
                      </div>

                      <div
                        v-else-if="!userStore.isLoggedIn"
                        class="flex flex-col sm:flex-row items-center justify-between gap-2 text-xs"
                      >
                        <span class="text-text-secondary">برای دانلود قسمت‌ها ابتدا وارد حساب کاربری خود شوید.</span>
                        <NuxtLink
                          to="/login"
                          class="bg-accent hover:bg-accent-hover text-white font-bold px-4 py-1.5 rounded-lg transition-colors"
                        >
                          ورود
                        </NuxtLink>
                      </div>

                      <!-- نمایش تفکیک‌شده لینک‌های زیرنویس فارسی و دوبله فارسی هر قسمت -->
                      <div v-else class="space-y-3">
                        <div
                          v-for="group in getEpisodeDownloadGroups(season.seasonNumber, ep)"
                          :key="group.key"
                          class="rounded-lg border overflow-hidden"
                          :class="group.boxClass"
                        >
                          <div
                            v-if="group.showHeader"
                            class="flex items-center justify-between px-3 py-1.5 border-b text-xs font-bold"
                            :class="group.headerClass"
                          >
                            <span :class="group.titleClass">{{ group.title }}</span>
                            <span class="text-[10px] px-1.5 py-0.5 rounded-full" :class="group.countClass">
                              {{ group.items.length.toLocaleString('fa-IR') }} کیفیت
                            </span>
                          </div>

                          <ul class="p-2 space-y-1.5">
                            <li
                              v-for="(dl, idx) in group.items"
                              :key="`${group.key}-${dl.quality}-${idx}`"
                              class="flex items-center justify-between gap-3 bg-bg-card rounded-lg px-3 py-2 border border-white/5 text-xs"
                              :class="{ 'opacity-60': dl.locked }"
                            >
                              <div class="flex items-center gap-2.5 min-w-0 flex-wrap">
                                <span class="font-inter font-bold text-text-primary w-11">{{ dl.label }}</span>
                                <span v-if="dl.badge" class="text-[10px] font-inter font-bold bg-gold/20 text-gold rounded px-1.5 py-0.5">
                                  {{ dl.badge }}
                                </span>
                                <span v-if="dl.customLabel" class="text-[11px] rounded px-2 py-0.5" :class="group.pillClass">
                                  {{ dl.customLabel }}
                                </span>
                                <span class="text-text-muted truncate">{{ dl.sizeText }}</span>
                              </div>

                              <NuxtLink
                                v-if="dl.locked"
                                to="/panel/subscription"
                                class="font-semibold text-accent hover:text-accent-hover whitespace-nowrap"
                              >
                                ارتقا به ویژه
                              </NuxtLink>

                              <a
                                v-else
                                :href="dl.url"
                                :download="dl.filename"
                                target="_blank"
                                rel="noopener"
                                class="inline-flex items-center gap-1 bg-accent hover:bg-accent-hover text-white font-bold px-3 py-1.5 rounded-lg transition-colors whitespace-nowrap"
                                @click="onEpisodeDownload(season.seasonNumber, ep.number, dl.customLabel ? `${dl.label} (${dl.customLabel})` : dl.label)"
                              >
                                دانلود
                              </a>
                            </li>
                          </ul>
                        </div>
                      </div>

                      <!-- دانلود زیرنویس این قسمت -->
                      <div
                        v-if="userStore.isLoggedIn && subtitles && subtitles.length"
                        class="pt-2 mt-2 border-t border-white/10 flex flex-wrap items-center gap-2"
                      >
                        <span class="text-[11px] font-semibold text-text-secondary">دانلود فایل زیرنویس:</span>
                        <a
                          v-for="sub in subtitles"
                          :key="`${season.seasonNumber}-${ep.number}-${sub.srclang}`"
                          :href="sub.src"
                          :download="episodeSubtitleFilename(season.seasonNumber, ep.number, sub)"
                          target="_blank"
                          rel="noopener"
                          class="inline-flex items-center gap-1.5 bg-bg-card hover:bg-white/10 border border-white/10 hover:border-accent text-text-primary text-[11px] font-semibold px-2.5 py-1.5 rounded-lg transition-colors"
                          @click="onEpisodeSubtitleDownload(season.seasonNumber, ep.number, sub.label)"
                        >
                          <svg width="12" height="12" viewBox="0 0 24 24" fill="currentColor" class="text-accent" aria-hidden="true">
                            <path d="M19 9h-4V3H9v6H5l7 7 7-7zM5 18v2h14v-2H5z" />
                          </svg>
                          {{ sub.label }}
                          <span class="font-inter uppercase text-[9px] text-text-muted">{{ subtitleExt(sub.src) }}</span>
                        </a>
                      </div>
                    </div>
                  </div>
                </div>
              </li>
            </ul>
          </div>
        </div>
      </div>
    </div>

    <p v-if="lastNotice" class="mt-4 text-xs text-green-400" role="status">{{ lastNotice }}</p>
  </section>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { useUserStore } from '../stores/user'
import type { SeasonItem, EpisodeItem, SubtitleItem } from '../stores/movies'

const props = defineProps<{
  movieId: number
  title: string
  seasonsCount?: number
  episodesCount?: number
  defaultDuration?: number
  fallbackVideoUrl: string
  seasonList?: SeasonItem[]
  subtitles?: SubtitleItem[]
  activeSeason?: number
  activeEpisodeNumber?: number
}>()

const emit = defineEmits<{
  'select-episode': [payload: { seasonNumber: number; episode: EpisodeItem; videoUrl: string }]
}>()

const userStore = useUserStore()
const plan = computed(() => userStore.profile?.plan ?? 'free')

const QUALITIES = [
  { quality: '480', label: '480p', kbps: 1400, premium: false, badge: '' },
  { quality: '720', label: '720p', kbps: 2800, premium: false, badge: 'HD' },
  { quality: '1080', label: '1080p', kbps: 5000, premium: true, badge: 'FHD' },
]

const seasonsData = computed<SeasonItem[]>(() => {
  if (props.seasonList && props.seasonList.length > 0) return props.seasonList

  const sCount = Math.max(1, props.seasonsCount ?? 1)
  const totalEps = Math.max(sCount, props.episodesCount ?? sCount * 8)
  const basePerSeason = Math.floor(totalEps / sCount)
  const remainder = totalEps % sCount
  const epDuration = props.defaultDuration || 50

  return Array.from({ length: sCount }, (_, idx) => {
    const seasonNumber = idx + 1
    const count = basePerSeason + (idx < remainder ? 1 : 0)
    const episodes: EpisodeItem[] = Array.from({ length: count }, (_, eIdx) => ({
      number: eIdx + 1,
      title: `قسمت ${(eIdx + 1).toLocaleString('fa-IR')}`,
      duration: epDuration,
      video_url: props.fallbackVideoUrl,
    }))
    return {
      seasonNumber,
      title: `فصل ${seasonNumber.toLocaleString('fa-IR')}`,
      episodes,
    }
  })
})

const totalEpisodesCount = computed(() =>
  seasonsData.value.reduce((acc, s) => acc + s.episodes.length, 0),
)

// فصل اول به صورت پیش‌فرض باز است
const openSeasons = ref<number[]>([1])
const openDownloadKey = ref<string | null>(null)
const lastNotice = ref('')

const allSeasonsOpen = computed(
  () => seasonsData.value.length > 0 && openSeasons.value.length === seasonsData.value.length,
)

function isSeasonOpen(num: number) {
  return openSeasons.value.includes(num)
}

function toggleSeason(num: number) {
  if (isSeasonOpen(num)) {
    openSeasons.value = openSeasons.value.filter((n) => n !== num)
  } else {
    openSeasons.value = [...openSeasons.value, num]
  }
}

function toggleAllSeasons() {
  if (allSeasonsOpen.value) {
    openSeasons.value = []
    openDownloadKey.value = null
  } else {
    openSeasons.value = seasonsData.value.map((s) => s.seasonNumber)
  }
}

function isActive(seasonNum: number, epNum: number) {
  return props.activeSeason === seasonNum && props.activeEpisodeNumber === epNum
}

function isDownloadOpen(seasonNum: number, epNum: number) {
  return openDownloadKey.value === `${seasonNum}-${epNum}`
}

function toggleDownload(seasonNum: number, epNum: number) {
  const key = `${seasonNum}-${epNum}`
  openDownloadKey.value = openDownloadKey.value === key ? null : key
}

function playEpisode(seasonNumber: number, ep: EpisodeItem) {
  const videoUrl = ep.video_url?.trim() || props.fallbackVideoUrl
  emit('select-episode', { seasonNumber, episode: ep, videoUrl })
}

function formatSize(mb: number): string {
  const fmt = (n: number) => n.toLocaleString('fa-IR', { maximumFractionDigits: 1 })
  return mb >= 1024 ? `${fmt(mb / 1024)} گیگابایت` : `${fmt(Math.round(mb))} مگابایت`
}

const safeName = computed(() => props.title.replace(/[\/:*?"<>|\s]+/g, '_'))

function getEpisodeDownloads(seasonNum: number, ep: EpisodeItem) {
  const dur = ep.duration || props.defaultDuration || 50
  const tag = `S${String(seasonNum).padStart(2, '0')}E${String(ep.number).padStart(2, '0')}`

  if (ep.download_links && ep.download_links.length > 0) {
    return ep.download_links
      .filter((src) => src.url && src.url.trim())
      .map((src) => {
        const meta = QUALITIES.find((q) => q.quality === src.quality) ?? {
          quality: src.quality,
          label: `${src.quality}p`,
          kbps: 2800,
          premium: src.quality === '1080' || src.quality === '2160',
          badge: '',
        }
        const mb = src.sizeMB && src.sizeMB > 0 ? src.sizeMB : (dur * 60 * meta.kbps) / 8 / 1024
        return {
          quality: src.quality,
          label: meta.label,
          badge: meta.badge,
          customLabel: src.label?.trim() || '',
          url: src.url.trim(),
          sizeText: formatSize(mb),
          filename: `${safeName.value}_${tag}_${meta.label}.mp4`,
          locked: meta.premium && plan.value !== 'premium',
        }
      })
  }

  // وقتی برای این قسمت لینک دانلودی ثبت نشده باشد، لینک ساختگی ساخته نمی‌شود تا «به زودی» نمایش داده شود
  return []
}

// تفکیک لینک‌های هر قسمت سریال به دوبله فارسی، زیرنویس چسبیده و زبان اصلی
function getEpisodeDownloadGroups(seasonNum: number, ep: EpisodeItem) {
  const all = getEpisodeDownloads(seasonNum, ep)
  const dubbed = all.filter((d) => d.customLabel.includes('دوبله'))
  const subbed = all.filter((d) => !d.customLabel.includes('دوبله') && d.customLabel.includes('زیرنویس'))
  const original = all.filter((d) => !d.customLabel.includes('دوبله') && !d.customLabel.includes('زیرنویس'))

  const groups: Array<{
    key: 'dubbed' | 'subbed' | 'original'
    title: string
    showHeader: boolean
    boxClass: string
    headerClass: string
    titleClass: string
    countClass: string
    pillClass: string
    items: typeof all
  }> = []

  if (subbed.length) {
    groups.push({
      key: 'subbed',
      title: 'نسخه زیرنویس فارسی',
      showHeader: true,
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
      showHeader: true,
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
      title: 'نسخه زبان اصلی / سایر لینک‌ها',
      showHeader: dubbed.length > 0 || subbed.length > 0,
      boxClass: 'border-white/10 bg-transparent',
      headerClass: 'bg-white/5 border-white/10',
      titleClass: 'text-text-primary',
      countClass: 'bg-white/10 text-text-secondary',
      pillClass: 'bg-white/10 text-text-secondary',
      items: original,
    })
  }

  return groups
}

function onEpisodeDownload(seasonNum: number, epNum: number, qualityLabel: string) {
  const info = `فصل ${seasonNum} قسمت ${epNum} (${qualityLabel})`
  lastNotice.value = `دانلود ${info} شروع شد.`
  userStore.addDownload(props.movieId, info)
  setTimeout(() => (lastNotice.value = ''), 3500)
}

function subtitleExt(src: string): string {
  const m = src.split('?')[0].match(/\.([a-zA-Z0-9]+)$/)
  return (m?.[1] || 'vtt').toLowerCase()
}

function episodeSubtitleFilename(seasonNum: number, epNum: number, sub: SubtitleItem): string {
  const tag = `S${String(seasonNum).padStart(2, '0')}E${String(epNum).padStart(2, '0')}`
  return `${safeName.value}_${tag}_${sub.srclang || 'sub'}.${subtitleExt(sub.src)}`
}

function onEpisodeSubtitleDownload(seasonNum: number, epNum: number, subLabel: string) {
  const info = `زیرنویس ${subLabel} فصل ${seasonNum} قسمت ${epNum}`
  lastNotice.value = `دانلود ${info} شروع شد.`
  userStore.addDownload(props.movieId, info)
  setTimeout(() => (lastNotice.value = ''), 3500)
}
</script>

<style scoped>
.accordion-grid {
  display: grid;
  transition: grid-template-rows 0.32s cubic-bezier(0.4, 0, 0.2, 1), opacity 0.25s ease;
}
.accordion-open {
  grid-template-rows: 1fr;
  opacity: 1;
}
.accordion-closed {
  grid-template-rows: 0fr;
  opacity: 0;
}
.accordion-inner {
  overflow: hidden;
  min-height: 0;
}
</style>
