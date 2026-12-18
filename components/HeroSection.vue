<!-- iranflix/components/HeroSection.vue — اسلایدر سینمایی انیمیشن‌دار برای فیلم‌های ویژه -->
<template>
  <section
    v-if="currentMovie"
    class="relative w-full h-[88vh] min-h-[560px] max-h-[860px] overflow-hidden select-none"
    aria-label="فیلم‌های ویژه"
    @mouseenter="paused = true"
    @mouseleave="paused = false"
  >
    <!-- پس‌زمینه تمام‌صفحه با انیمیشن زوم سینمایی (Ken Burns) و محوشدگی نرم -->
    <Transition name="hero-bg">
      <div
        :key="currentMovie.id"
        class="absolute inset-0 hero-kenburns bg-cover bg-center"
        :style="{ backgroundImage: `url('${currentMovie.backdrop}')` }"
      />
    </Transition>

    <!-- لایه‌های گرادیان سینمایی برای خوانایی کامل در دارک و لایت مود -->
    <div class="absolute inset-0 bg-gradient-to-t from-bg-primary via-black/45 to-black/35"></div>
    <div class="absolute inset-0 bg-gradient-to-l from-black/85 via-black/45 to-transparent"></div>
    <div class="absolute inset-x-0 bottom-0 h-32 bg-gradient-to-t from-bg-primary to-transparent"></div>

    <!-- دکمه‌های قبلی / بعدی -->
    <template v-if="slides.length > 1">
      <button
        type="button"
        aria-label="اسلاید قبلی"
        class="hidden md:flex absolute start-4 top-1/2 -translate-y-1/2 z-20 w-11 h-11 rounded-full items-center justify-center bg-black/45 hover:bg-accent text-white border border-white/15 backdrop-blur-md transition-all duration-200 hover:scale-105"
        @click="prevSlide"
      >
        <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
          <path d="M8.59 16.59L13.17 12 8.59 7.41 10 6l6 6-6 6z" />
        </svg>
      </button>

      <button
        type="button"
        aria-label="اسلاید بعدی"
        class="hidden md:flex absolute end-4 top-1/2 -translate-y-1/2 z-20 w-11 h-11 rounded-full items-center justify-center bg-black/45 hover:bg-accent text-white border border-white/15 backdrop-blur-md transition-all duration-200 hover:scale-105"
        @click="nextSlide"
      >
        <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
          <path d="M15.41 16.59L10.83 12l4.58-4.59L14 6l-6 6 6 6z" />
        </svg>
      </button>
    </template>

    <!-- محتوای اصلی هیرو -->
    <div class="relative z-10 max-w-screen-2xl mx-auto h-full px-6 md:px-14 pt-24 pb-24 flex items-end justify-between gap-10">
      <!-- متن و دکمه‌ها (با انیمیشن ورود پلکانی) -->
      <Transition name="hero-content" mode="out-in">
        <div :key="currentMovie.id" class="max-w-2xl space-y-4">
          <div class="flex flex-wrap items-center gap-2.5 hero-stagger-1">
            <span class="inline-flex items-center gap-1.5 bg-accent/90 text-white text-xs font-vazir font-bold px-3 py-1 rounded-full shadow-lg shadow-accent/30">
              <span class="w-1.5 h-1.5 rounded-full bg-white animate-pulse"></span>
              {{ currentMovie.type === 'series' ? 'سریال ویژه' : 'فیلم ویژه' }}
            </span>
            <RatingBadge :score="currentMovie.imdb.toFixed(1)" />
            <span class="text-white/80 font-inter text-xs bg-black/40 backdrop-blur-sm border border-white/10 px-2.5 py-1 rounded-full">
              {{ currentMovie.year }}
            </span>
            <span class="text-white/80 font-vazir text-xs bg-black/40 backdrop-blur-sm border border-white/10 px-2.5 py-1 rounded-full">
              {{ formatDuration(currentMovie.duration) }}
            </span>
          </div>

          <h1 class="hero-stagger-2 text-4xl sm:text-5xl md:text-6xl font-vazir font-extrabold text-white text-shadow leading-tight">
            {{ currentMovie.title_fa }}
          </h1>

          <p v-if="currentMovie.title_en" class="hero-stagger-2 text-white/65 font-inter text-sm md:text-base tracking-wide">
            {{ currentMovie.title_en }}
          </p>

          <div class="hero-stagger-3 flex flex-wrap gap-2">
            <GenreTag v-for="g in currentMovie.genre.slice(0, 4)" :key="g" :genre="g" />
          </div>

          <p class="hero-stagger-3 text-white/85 font-vazir text-sm md:text-base leading-relaxed line-clamp-3 max-w-xl">
            {{ currentMovie.synopsis_fa }}
          </p>

          <div class="hero-stagger-4 flex flex-wrap items-center gap-3 pt-2">
            <NuxtLink
              :to="`/movie/${currentMovie.id}`"
              class="inline-flex items-center gap-2 bg-accent hover:bg-accent-hover text-white font-vazir font-bold px-7 py-3 rounded-xl shadow-lg shadow-accent/35 hover:shadow-accent/55 hover:-translate-y-0.5 transition-all duration-200 text-sm md:text-base"
            >
              <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M8 5v14l11-7z" />
              </svg>
              پخش و دانلود
            </NuxtLink>

            <button
              type="button"
              class="inline-flex items-center gap-2 bg-white/15 hover:bg-white/25 backdrop-blur-md text-white font-vazir font-semibold px-5 py-3 rounded-xl border border-white/20 transition-all duration-200 text-sm md:text-base"
              @click="toggleWatchlist"
            >
              <svg width="17" height="17" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path v-if="inWatchlist" d="M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
                <path v-else d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z" />
              </svg>
              {{ inWatchlist ? 'در لیست من' : 'افزودن به لیست' }}
            </button>

            <NuxtLink
              :to="`/movie/${currentMovie.id}`"
              class="hidden sm:inline-flex items-center gap-1.5 text-white/85 hover:text-white font-vazir text-sm px-3 py-3 transition-colors"
            >
              جزئیات بیشتر
              <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M15.41 16.59L10.83 12l4.58-4.59L14 6l-6 6 6 6z" />
              </svg>
            </NuxtLink>
          </div>
        </div>
      </Transition>

      <!-- کارت پوستر شناور در دسکتاپ -->
      <Transition name="hero-poster" mode="out-in">
        <NuxtLink
          :key="currentMovie.id"
          :to="`/movie/${currentMovie.id}`"
          class="hidden lg:block shrink-0 group relative w-56 xl:w-64 aspect-[2/3] rounded-2xl overflow-hidden border-2 border-white/20 shadow-2xl shadow-black/70 hover:scale-[1.03] transition-transform duration-300"
        >
          <div
            v-if="!posterLoaded"
            class="absolute inset-0 flex items-center justify-center pointer-events-none select-none z-[1] overflow-hidden"
            aria-hidden="true"
          >
            <ContentLoader :width="220" :height="330" :speed="1.5" class="absolute inset-0">
              <rect x="0" y="0" rx="16" ry="16" width="220" height="330" />
            </ContentLoader>
            <span class="relative font-inter font-extrabold text-sm tracking-wider lowercase opacity-20">
              <span class="text-accent">netflix</span> <span class="text-text-primary">iran</span>
            </span>
          </div>
          <img
            :src="currentMovie.poster"
            :alt="currentMovie.title_fa"
            class="w-full h-full object-cover transition-opacity duration-500"
            :class="posterLoaded ? 'opacity-100' : 'opacity-0'"
            @load="posterLoaded = true"
            @error="posterLoaded = true"
          />
          <div class="absolute inset-0 bg-gradient-to-t from-black/70 via-transparent to-transparent opacity-0 group-hover:opacity-100 transition-opacity flex items-end p-4">
            <span class="text-xs font-vazir font-bold text-white">مشاهده صفحه فیلم ←</span>
          </div>
        </NuxtLink>
      </Transition>
    </div>

    <!-- نوار پایین: پیش‌نمایش کوچک اسلایدها + نوار پیشرفت انیمیشن‌دار -->
    <div
      v-if="slides.length > 1"
      class="absolute inset-x-0 bottom-5 z-20 max-w-screen-2xl mx-auto px-6 md:px-14 flex items-center justify-between gap-4"
    >
      <div class="flex items-center gap-2.5 overflow-x-auto py-1">
        <button
          v-for="(item, idx) in slides"
          :key="item.id"
          type="button"
          class="group relative flex items-center gap-2.5 rounded-xl px-2.5 py-1.5 border backdrop-blur-md transition-all duration-200 text-start shrink-0"
          :class="
            idx === activeIndex
              ? 'bg-black/70 border-accent text-white shadow-lg shadow-accent/20'
              : 'bg-black/40 border-white/10 text-white/70 hover:bg-black/60 hover:text-white'
          "
          @click="goToSlide(idx)"
        >
          <img
            :src="item.poster"
            :alt="item.title_fa"
            class="w-7 h-10 rounded-md object-cover shrink-0"
          />
          <div class="hidden sm:block max-w-[120px]">
            <p class="text-xs font-vazir font-bold truncate">{{ item.title_fa }}</p>
            <p class="text-[10px] font-inter opacity-75">{{ item.year }}</p>
          </div>

          <!-- نوار پیشرفت زمان اسلاید فعال -->
          <span
            v-if="idx === activeIndex"
            class="absolute bottom-0 inset-x-2 h-0.5 bg-white/20 rounded-full overflow-hidden"
          >
            <span
              class="block h-full bg-accent hero-progress-bar"
              :style="{
                animationDuration: `${AUTOPLAY_MS}ms`,
                animationPlayState: paused ? 'paused' : 'running',
              }"
            />
          </span>
        </button>
      </div>

      <span class="hidden md:inline-block text-xs font-inter text-white/60 shrink-0">
        {{ String(activeIndex + 1).padStart(2, '0') }} / {{ String(slides.length).padStart(2, '0') }}
      </span>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import type { Movie } from '../stores/movies'
import { useUserStore } from '../stores/user'

const AUTOPLAY_MS = 6500

const props = defineProps<{
  movie?: Movie
  movies?: Movie[]
}>()

const router = useRouter()
const userStore = useUserStore()

const slides = computed<Movie[]>(() => {
  if (props.movies && props.movies.length > 0) return props.movies.slice(0, 5)
  return props.movie ? [props.movie] : []
})

const activeIndex = ref(0)
const paused = ref(false)
const posterLoaded = ref(false)
let timer: ReturnType<typeof setInterval> | null = null

const currentMovie = computed(() => slides.value[activeIndex.value] ?? slides.value[0] ?? null)
const inWatchlist = computed(() => (currentMovie.value ? userStore.isInWatchlist(currentMovie.value.id) : false))

function nextSlide() {
  if (slides.value.length <= 1) return
  activeIndex.value = (activeIndex.value + 1) % slides.value.length
}

function prevSlide() {
  if (slides.value.length <= 1) return
  activeIndex.value = (activeIndex.value - 1 + slides.value.length) % slides.value.length
}

function goToSlide(idx: number) {
  activeIndex.value = idx
  restartTimer()
}

function toggleWatchlist() {
  if (!currentMovie.value) return
  if (!userStore.isLoggedIn) {
    router.push('/login')
    return
  }
  userStore.toggleWatchlist(currentMovie.value.id)
}

function startTimer() {
  stopTimer()
  if (slides.value.length <= 1) return
  timer = setInterval(() => {
    if (!paused.value) nextSlide()
  }, AUTOPLAY_MS)
}

function stopTimer() {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
}

function restartTimer() {
  startTimer()
}

onMounted(() => startTimer())
onBeforeUnmount(() => stopTimer())

watch(currentMovie, () => {
  posterLoaded.value = false
})

watch(
  () => slides.value.length,
  () => {
    activeIndex.value = 0
    startTimer()
  },
)

function formatDuration(min: number): string {
  const h = Math.floor(min / 60)
  const m = min % 60
  if (h === 0) return `${m} دقیقه`
  return `${h} ساعت${m > 0 ? ` و ${m} دقیقه` : ''}`
}
</script>

<style scoped>
/* Ken Burns slow zoom */
@keyframes kenburns {
  0% {
    transform: scale(1.02);
  }
  100% {
    transform: scale(1.12);
  }
}
.hero-kenburns {
  animation: kenburns 10s ease-out forwards;
  will-change: transform, opacity;
}

/* Crossfade background */
.hero-bg-enter-active,
.hero-bg-leave-active {
  transition: opacity 0.9s ease;
}
.hero-bg-enter-from,
.hero-bg-leave-to {
  opacity: 0;
}

/* Content transition */
.hero-content-enter-active {
  transition: all 0.55s cubic-bezier(0.22, 1, 0.36, 1);
}
.hero-content-leave-active {
  transition: all 0.3s ease;
}
.hero-content-enter-from {
  opacity: 0;
  transform: translateY(18px);
}
.hero-content-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}

/* Floating poster transition */
.hero-poster-enter-active {
  transition: all 0.6s cubic-bezier(0.22, 1, 0.36, 1);
}
.hero-poster-leave-active {
  transition: all 0.3s ease;
}
.hero-poster-enter-from {
  opacity: 0;
  transform: translateY(20px) scale(0.95);
}
.hero-poster-leave-to {
  opacity: 0;
  transform: scale(0.95);
}

/* Progress bar countdown */
@keyframes heroProgress {
  from {
    width: 0%;
  }
  to {
    width: 100%;
  }
}
.hero-progress-bar {
  animation-name: heroProgress;
  animation-timing-function: linear;
  animation-fill-mode: forwards;
}

/* Staggered fade-up */
@keyframes staggerIn {
  from {
    opacity: 0;
    transform: translateY(12px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}
.hero-stagger-1 { animation: staggerIn 0.45s ease both 0.05s; }
.hero-stagger-2 { animation: staggerIn 0.5s ease both 0.12s; }
.hero-stagger-3 { animation: staggerIn 0.55s ease both 0.2s; }
.hero-stagger-4 { animation: staggerIn 0.6s ease both 0.28s; }
</style>
