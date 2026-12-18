<!-- components/AppNavbar.vue -->
<template>
  <header
    :class="[
      'fixed top-0 inset-x-0 z-50 transition-all duration-300',
      useHeroOverlay
        ? 'bg-gradient-to-b from-black/75 to-transparent'
        : 'bg-bg-primary/95 backdrop-cinema shadow-lg'
    ]"
  >
    <nav class="max-w-screen-2xl mx-auto px-3 sm:px-4 md:px-8 h-16 flex items-center justify-between gap-2" role="navigation" aria-label="ناوبری اصلی">
      <!-- Logo -->
      <NuxtLink to="/" class="flex items-center gap-1 shrink-0" aria-label="ایران‌نتفلیکس - صفحه اصلی">
        <AppLogo :light-on-hero="useHeroOverlay" />
      </NuxtLink>

      <!-- Main nav links (desktop) -->
      <ul class="hidden md:flex items-center gap-6 font-vazir text-sm" role="list">
        <li>
          <NuxtLink
            to="/"
            :class="['transition-colors', useHeroOverlay ? 'text-white/85 hover:text-white' : 'text-text-secondary hover:text-text-primary']"
            active-class="!text-accent font-bold"
          >
            خانه
          </NuxtLink>
        </li>
        <li>
          <NuxtLink
            to="/movies"
            :class="['transition-colors', useHeroOverlay ? 'text-white/85 hover:text-white' : 'text-text-secondary hover:text-text-primary']"
            active-class="!text-accent font-bold"
          >
            فیلم‌ها
          </NuxtLink>
        </li>
        <li>
          <NuxtLink
            to="/series"
            :class="['transition-colors', useHeroOverlay ? 'text-white/85 hover:text-white' : 'text-text-secondary hover:text-text-primary']"
            active-class="!text-accent font-bold"
          >
            سریال‌ها
          </NuxtLink>
        </li>
      </ul>

      <!-- Left actions (RTL) -->
      <div class="flex items-center gap-1.5 sm:gap-2.5 shrink-0">
        <!-- گروه ابزارها: ذره‌بین + زنگوله + تم در کنار هم -->
        <div class="flex items-center gap-1">
          <!-- Search icon -->
          <NuxtLink
            to="/search"
            aria-label="جستجو"
            title="جستجو"
            :class="['w-9 h-9 flex items-center justify-center transition-colors rounded-full hover:bg-white/10', iconToneClass]"
          >
            <svg width="19" height="19" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
              <path d="M15.5 14h-.79l-.28-.27A6.471 6.471 0 0 0 16 9.5 6.5 6.5 0 1 0 9.5 16c1.61 0 3.09-.59 4.23-1.57l.27.28v.79l5 4.99L20.49 19l-4.99-5zm-6 0C7.01 14 5 11.99 5 9.5S7.01 5 9.5 5 14 7.01 14 9.5 11.99 14 9.5 14z"/>
            </svg>
          </NuxtLink>

          <!-- Notification bell -->
          <div class="relative" ref="notifRef">
            <button
              type="button"
              aria-label="اعلان‌ها"
              title="اعلان‌ها"
              :aria-expanded="showNotifs"
              :class="['relative w-9 h-9 flex items-center justify-center transition-colors rounded-full hover:bg-white/10', iconToneClass]"
              @click="toggleNotifs"
            >
              <svg width="19" height="19" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                <path d="M12 22c1.1 0 2-.9 2-2h-4c0 1.1.9 2 2 2zm6-6v-5c0-3.07-1.64-5.64-4.5-6.32V4c0-.83-.67-1.5-1.5-1.5s-1.5.67-1.5 1.5v.68C7.63 5.36 6 7.92 6 11v5l-2 2v1h16v-1l-2-2z"/>
              </svg>
              <span
                v-if="hasUnreadNotifs"
                class="absolute top-1.5 end-1.5 w-2 h-2 bg-accent rounded-full ring-2 ring-bg-primary"
                aria-hidden="true"
              />
            </button>

            <!-- پنل بازشونده اعلان‌ها -->
            <div
              v-if="showNotifs"
              class="fixed sm:absolute top-16 sm:top-12 inset-x-3 sm:inset-x-auto sm:end-0 sm:w-80 bg-bg-card rounded-2xl shadow-2xl border border-white/10 overflow-hidden z-50 animate-fadeIn font-vazir"
            >
              <div class="flex items-center justify-between px-4 py-3 border-b border-white/10 bg-bg-elevated/50">
                <h3 class="text-sm font-bold text-text-primary">اعلان‌ها</h3>
                <button
                  v-if="notifications.length && hasUnreadNotifs"
                  type="button"
                  class="text-[11px] font-semibold text-accent hover:text-accent-hover transition-colors"
                  @click="markAllRead"
                >
                  خوانده شد
                </button>
              </div>

              <ul v-if="notifications.length" class="max-h-72 overflow-y-auto divide-y divide-white/5">
                <li v-for="n in notifications" :key="n.id">
                  <NuxtLink
                    :to="n.to"
                    class="flex items-start gap-3 px-4 py-3 hover:bg-white/5 transition-colors"
                    @click="showNotifs = false"
                  >
                    <span class="w-8 h-8 rounded-lg bg-accent/15 text-accent flex items-center justify-center text-sm shrink-0">
                      {{ n.icon }}
                    </span>
                    <div class="min-w-0 flex-1">
                      <p class="text-xs font-bold text-text-primary leading-snug">{{ n.title }}</p>
                      <p class="text-[11px] text-text-muted mt-0.5 line-clamp-2">{{ n.desc }}</p>
                    </div>
                  </NuxtLink>
                </li>
              </ul>

              <p v-else class="p-6 text-center text-xs text-text-muted">
                اعلان جدیدی وجود ندارد.
              </p>
            </div>
          </div>

          <!-- Theme toggle (Dark / Light) -->
          <button
            type="button"
            :aria-label="theme === 'dark' ? 'تغییر به حالت روشن' : 'تغییر به حالت تاریک'"
            :title="theme === 'dark' ? 'حالت روشن' : 'حالت تاریک'"
            :class="['w-9 h-9 flex items-center justify-center transition-colors rounded-full hover:bg-white/10', iconToneClass]"
            @click="toggleTheme"
          >
            <svg v-if="theme === 'dark'" width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
              <path d="M12 7a5 5 0 1 0 0 10 5 5 0 0 0 0-10zm0-5a1 1 0 0 1 1 1v2a1 1 0 1 1-2 0V3a1 1 0 0 1 1-1zm0 16a1 1 0 0 1 1 1v2a1 1 0 1 1-2 0v-2a1 1 0 0 1 1-1zm9-7a1 1 0 0 1 0 2h-2a1 1 0 1 1 0-2h2zM5 11a1 1 0 0 1 0 2H3a1 1 0 1 1 0-2h2zm12.66-6.07a1 1 0 0 1 1.41 1.41l-1.41 1.42a1 1 0 0 1-1.42-1.42l1.42-1.41zM7.76 16.24a1 1 0 0 1 0 1.42l-1.42 1.41a1 1 0 1 1-1.41-1.41l1.41-1.42a1 1 0 0 1 1.42 0zm11.31 1.42a1 1 0 0 1-1.41 1.41l-1.42-1.41a1 1 0 1 1 1.42-1.42l1.41 1.42zM6.34 4.93l1.42 1.41a1 1 0 1 1-1.42 1.42L4.93 6.34a1 1 0 0 1 1.41-1.41z" />
            </svg>
            <svg v-else width="17" height="17" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
              <path d="M21 12.79A9 9 0 1 1 11.21 3a7 7 0 0 0 9.79 9.79z" />
            </svg>
          </button>
        </div>

        <!-- VIP CTA -->
        <NuxtLink
          v-if="!userStore.isLoggedIn || userStore.profile?.plan !== 'premium'"
          :to="userStore.isLoggedIn ? '/panel/subscription' : '/register'"
          class="hidden sm:inline-flex items-center gap-1.5 bg-accent hover:bg-accent-hover text-white text-xs font-vazir font-bold px-3.5 py-2 rounded-lg transition-colors"
        >
          <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
            <path d="M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"/>
          </svg>
          عضویت ویژه
        </NuxtLink>

        <!-- User avatar / login -->
        <div class="relative" ref="userMenuRef" v-if="userStore.isLoggedIn">
          <button
            type="button"
            class="w-9 h-9 rounded-full overflow-hidden ring-2 ring-accent/60 hover:ring-accent transition-all"
            aria-label="منوی کاربر"
            :aria-expanded="showUserMenu"
            @click="toggleUserMenu"
          >
            <img :src="userStore.profile?.avatar" alt="آواتار کاربر" class="w-full h-full object-cover" />
          </button>

          <!-- منوی دسکتاپ -->
          <div
            v-if="showUserMenu"
            class="hidden md:block absolute end-0 top-12 w-56 bg-bg-card rounded-2xl shadow-2xl border border-white/10 overflow-hidden z-50 animate-fadeIn font-vazir"
          >
            <div class="px-4 py-3 border-b border-white/10 bg-bg-elevated/50">
              <p class="text-sm font-bold text-text-primary truncate">{{ userStore.profile?.name }}</p>
              <p class="text-xs text-text-muted truncate" dir="ltr" style="text-align: right">{{ userStore.profile?.email }}</p>
            </div>
            <ul class="py-1.5">
              <li v-for="link in profileLinks" :key="link.to">
                <NuxtLink
                  :to="link.to"
                  class="flex items-center gap-2.5 w-full text-start px-4 py-2 text-sm text-text-secondary hover:bg-white/5 hover:text-text-primary transition-colors"
                  @click="showUserMenu = false"
                >
                  <span>{{ link.icon }}</span>
                  <span>{{ link.label }}</span>
                </NuxtLink>
              </li>
              <li v-if="userStore.isAdmin" class="border-t border-white/10 mt-1 pt-1">
                <NuxtLink
                  to="/admin"
                  class="flex items-center gap-2.5 w-full text-start px-4 py-2 text-sm font-semibold text-gold hover:bg-white/5 transition-colors"
                  @click="showUserMenu = false"
                >
                  <span>🛠️</span>
                  <span>پنل مدیریت</span>
                </NuxtLink>
              </li>
              <li class="border-t border-white/10 mt-1 pt-1">
                <button
                  type="button"
                  class="flex items-center gap-2.5 w-full text-start px-4 py-2 text-sm text-accent hover:bg-white/5 transition-colors"
                  @click="logout"
                >
                  <span>🚪</span>
                  <span>خروج از حساب</span>
                </button>
              </li>
            </ul>
          </div>
        </div>

        <NuxtLink
          v-else
          to="/login"
          :class="['text-sm font-vazir font-semibold px-2 py-1 transition-colors', iconToneClass]"
        >
          ورود
        </NuxtLink>

        <!-- Mobile menu toggle -->
        <button
          type="button"
          :class="['md:hidden w-9 h-9 flex items-center justify-center rounded-full hover:bg-white/10', iconToneClass]"
          aria-label="منوی موبایل"
          :aria-expanded="mobileMenu"
          @click="toggleMobileMenu"
        >
          <svg width="22" height="22" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
            <path v-if="!mobileMenu" d="M3 18h18v-2H3v2zm0-5h18v-2H3v2zm0-7v2h18V6H3z"/>
            <path v-else d="M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z"/>
          </svg>
        </button>
      </div>
    </nav>

    <!-- Mobile nav -->
    <div v-if="mobileMenu" class="md:hidden bg-bg-card border-t border-white/10 px-4 py-4 font-vazir shadow-xl animate-fadeIn">
      <ul class="space-y-2">
        <li>
          <NuxtLink to="/" class="block px-3 py-2 rounded-lg text-sm text-text-secondary hover:bg-white/5 hover:text-text-primary" active-class="!text-accent font-bold bg-accent/10" @click="mobileMenu = false">
            خانه
          </NuxtLink>
        </li>
        <li>
          <NuxtLink to="/movies" class="block px-3 py-2 rounded-lg text-sm text-text-secondary hover:bg-white/5 hover:text-text-primary" active-class="!text-accent font-bold bg-accent/10" @click="mobileMenu = false">
            فیلم‌ها
          </NuxtLink>
        </li>
        <li>
          <NuxtLink to="/series" class="block px-3 py-2 rounded-lg text-sm text-text-secondary hover:bg-white/5 hover:text-text-primary" active-class="!text-accent font-bold bg-accent/10" @click="mobileMenu = false">
            سریال‌ها
          </NuxtLink>
        </li>
        <li v-if="!userStore.isLoggedIn || userStore.profile?.plan !== 'premium'">
          <NuxtLink :to="userStore.isLoggedIn ? '/panel/subscription' : '/register'" class="block px-3 py-2 rounded-lg text-sm text-accent font-bold hover:bg-accent/10" @click="mobileMenu = false">
            💎 عضویت ویژه
          </NuxtLink>
        </li>
      </ul>
    </div>
  </header>

  <!-- کشوی حرفه‌ای پروفایل کاربری در موبایل (تمام‌ارتفاع، خوانا و بدون بریدگی) -->
  <Teleport to="body">
    <Transition name="fade">
      <div
        v-if="showUserMenu && userStore.isLoggedIn"
        class="md:hidden fixed inset-0 z-[120] bg-black/60 backdrop-blur-sm flex justify-end font-vazir"
        dir="rtl"
        @click.self="showUserMenu = false"
      >
        <div class="w-[84vw] max-w-[320px] h-full bg-bg-card border-s border-white/10 shadow-2xl flex flex-col overflow-y-auto">
          <!-- هدر پروفایل -->
          <div class="p-5 bg-bg-elevated/70 border-b border-white/10 flex items-center justify-between gap-3">
            <div class="flex items-center gap-3 min-w-0">
              <img :src="userStore.profile?.avatar" alt="" class="w-12 h-12 rounded-full object-cover ring-2 ring-accent shrink-0" />
              <div class="min-w-0">
                <p class="text-sm font-bold text-text-primary truncate">{{ userStore.profile?.name }}</p>
                <p class="text-xs text-text-muted truncate" dir="ltr" style="text-align: right">{{ userStore.profile?.email }}</p>
                <span class="inline-block mt-1 text-[10px] font-bold px-2 py-0.5 rounded-full bg-accent/15 text-accent">
                  {{ userStore.profile?.plan === 'premium' ? 'اشتراک ویژه' : 'اشتراک رایگان' }}
                </span>
              </div>
            </div>
            <button
              type="button"
              aria-label="بستن منو"
              class="w-8 h-8 rounded-lg flex items-center justify-center text-text-muted hover:text-text-primary hover:bg-white/10 shrink-0"
              @click="showUserMenu = false"
            >
              ✕
            </button>
          </div>

          <!-- آمار سریع -->
          <div class="grid grid-cols-3 gap-2 p-4 border-b border-white/10 text-center">
            <div class="bg-bg-elevated/60 rounded-xl py-2 px-1">
              <p class="text-sm font-bold text-text-primary">{{ userStore.watchlist.length.toLocaleString('fa-IR') }}</p>
              <p class="text-[10px] text-text-muted">لیست من</p>
            </div>
            <div class="bg-bg-elevated/60 rounded-xl py-2 px-1">
              <p class="text-sm font-bold text-text-primary">{{ userStore.watchHistory.length.toLocaleString('fa-IR') }}</p>
              <p class="text-[10px] text-text-muted">تماشاشده</p>
            </div>
            <div class="bg-bg-elevated/60 rounded-xl py-2 px-1">
              <p class="text-sm font-bold text-text-primary">{{ userStore.downloads.length.toLocaleString('fa-IR') }}</p>
              <p class="text-[10px] text-text-muted">دانلودها</p>
            </div>
          </div>

          <!-- لینک‌های دسترسی -->
          <nav class="p-3 space-y-1 flex-1">
            <NuxtLink
              v-for="link in profileLinks"
              :key="link.to"
              :to="link.to"
              class="flex items-center gap-3 px-3.5 py-2.5 rounded-xl text-sm text-text-secondary hover:bg-white/5 hover:text-text-primary transition-colors"
              exact-active-class="!bg-accent/15 !text-accent font-bold"
              @click="showUserMenu = false"
            >
              <span class="text-base">{{ link.icon }}</span>
              <span>{{ link.label }}</span>
            </NuxtLink>

            <NuxtLink
              v-if="userStore.isAdmin"
              to="/admin"
              class="flex items-center gap-3 px-3.5 py-2.5 rounded-xl text-sm font-semibold text-gold hover:bg-white/5 transition-colors mt-2 border-t border-white/10 pt-3"
              @click="showUserMenu = false"
            >
              <span class="text-base">🛠️</span>
              <span>پنل مدیریت</span>
            </NuxtLink>
          </nav>

          <!-- فوتر کشوی موبایل -->
          <div class="p-4 border-t border-white/10 space-y-2">
            <button
              type="button"
              class="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl bg-red-500/15 hover:bg-red-500/25 text-red-400 text-sm font-bold transition-colors"
              @click="logout"
            >
              <span>🚪</span>
              <span>خروج از حساب</span>
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useUserStore } from '../stores/user'
import { useMoviesStore } from '../stores/movies'
import { useTheme } from '../composables/useTheme'

const NOTIF_READ_KEY = 'irannetflix_notifs_read_v1'

const userStore = useUserStore()
const moviesStore = useMoviesStore()
const { theme, toggleTheme } = useTheme()
const route = useRoute()
const router = useRouter()

const scrolled = ref(false)
const showUserMenu = ref(false)
const showNotifs = ref(false)
const mobileMenu = ref(false)
const readNotifs = ref(false)

const userMenuRef = ref<HTMLElement | null>(null)
const notifRef = ref<HTMLElement | null>(null)

const isHeroPage = computed(() => route.path === '/' || route.path.startsWith('/movie/'))
const useHeroOverlay = computed(() => isHeroPage.value && !scrolled.value)
const iconToneClass = computed(() =>
  useHeroOverlay.value
    ? 'text-white/90 hover:text-white'
    : 'text-text-secondary hover:text-text-primary',
)

const profileLinks = [
  { to: '/panel', label: 'داشبورد پنل کاربری', icon: '📊' },
  { to: '/panel/watchlist', label: 'لیست من', icon: '📋' },
  { to: '/panel/history', label: 'تاریخچه تماشا', icon: '🕘' },
  { to: '/panel/downloads', label: 'دانلودها', icon: '⬇️' },
  { to: '/panel/comments', label: 'نظرات من', icon: '💬' },
  { to: '/panel/profile', label: 'تنظیمات پروفایل', icon: '👤' },
]

// اعلان‌های واقعی سایت: پاسخ مدیر به نظرات کاربر + جدیدترین فیلم‌ها/سریال‌ها
const notifications = computed(() => {
  const list: { id: string; icon: string; title: string; desc: string; to: string }[] = []

  if (userStore.isLoggedIn) {
    const userComments = moviesStore.getCommentsByUser(userStore.profile?.id, userStore.profile?.name)
    for (const c of userComments) {
      if (c.adminReply) {
        const m = moviesStore.getMovieById(c.movieId)
        list.push({
          id: `reply-${c.id}`,
          icon: '💬',
          title: `پاسخ مدیر به نظر شما${m ? ` درباره «${m.title_fa}»` : ''}`,
          desc: c.adminReply.text,
          to: '/panel/comments',
        })
      }
    }
  }

  const newest = [...moviesStore.all].sort((a, b) => b.id - a.id).slice(0, 3)
  for (const m of newest) {
    list.push({
      id: `movie-${m.id}`,
      icon: m.type === 'series' ? '📺' : '🎬',
      title: `${m.type === 'series' ? 'سریال جدید' : 'فیلم جدید'}: ${m.title_fa}`,
      desc: `سال ${m.year} · امتیاز IMDb ${m.imdb}`,
      to: `/movie/${m.id}`,
    })
  }

  return list
})

const hasUnreadNotifs = computed(() => notifications.value.length > 0 && !readNotifs.value)

function toggleNotifs() {
  showNotifs.value = !showNotifs.value
  if (showNotifs.value) {
    showUserMenu.value = false
    mobileMenu.value = false
  }
}

function toggleUserMenu() {
  showUserMenu.value = !showUserMenu.value
  if (showUserMenu.value) {
    showNotifs.value = false
    mobileMenu.value = false
  }
}

function toggleMobileMenu() {
  mobileMenu.value = !mobileMenu.value
  if (mobileMenu.value) {
    showUserMenu.value = false
    showNotifs.value = false
  }
}

function markAllRead() {
  readNotifs.value = true
  if (import.meta.client) localStorage.setItem(NOTIF_READ_KEY, '1')
}

function handleClickOutside(event: MouseEvent) {
  const target = event.target as Node
  if (userMenuRef.value && !userMenuRef.value.contains(target) && window.innerWidth >= 768) {
    showUserMenu.value = false
  }
  if (notifRef.value && !notifRef.value.contains(target)) {
    showNotifs.value = false
  }
}

function onScroll() {
  scrolled.value = window.scrollY > 20
}

function logout() {
  userStore.logout()
  showUserMenu.value = false
  router.push('/')
}

onMounted(() => {
  if (import.meta.client) {
    readNotifs.value = localStorage.getItem(NOTIF_READ_KEY) === '1'
  }
  window.addEventListener('scroll', onScroll, { passive: true })
  document.addEventListener('click', handleClickOutside)
})

onBeforeUnmount(() => {
  window.removeEventListener('scroll', onScroll)
  document.removeEventListener('click', handleClickOutside)
})
</script>
