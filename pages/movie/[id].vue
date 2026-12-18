<!-- /pages/movie/[id].vue -->
<template>
  <div>
    <div v-if="!movie" class="pt-20 text-center py-32">
      <div class="skeleton w-32 h-6 mx-auto rounded mb-4"></div>
      <div class="skeleton w-64 h-10 mx-auto rounded"></div>
    </div>

    <template v-else>
      <div class="relative w-full h-[50vh] min-h-[300px] overflow-hidden">
        <img
          :src="movie.backdrop"
          :alt="`تصویر پس‌زمینه ${movie.title_fa}`"
          class="absolute inset-0 w-full h-full object-cover"
          loading="lazy"
        />
        <div class="absolute inset-0 bg-gradient-to-b from-black/40 via-black/25 to-black/80"></div>
        <div class="absolute inset-0 bg-gradient-to-l from-black/75 via-black/25 to-transparent"></div>

        <div class="absolute bottom-8 end-8 md:end-12">
          <h1 class="text-3xl md:text-5xl font-vazir font-extrabold text-white text-shadow">
            {{ movie.title_fa }}
          </h1>
          <p class="text-white/80 font-inter text-lg mt-1 text-shadow">{{ movie.title_en }}</p>
        </div>
      </div>

      <div class="max-w-screen-xl mx-auto px-4 md:px-8 py-8">
        <div class="flex flex-col lg:flex-row-reverse gap-8">
          <div class="flex-1">
            <div
              v-if="activeEpisode"
              class="mb-2 flex items-center justify-between bg-bg-card border border-accent/30 rounded-lg px-4 py-2 text-xs font-vazir"
            >
              <span class="text-text-primary font-semibold">
                در حال پخش: فصل {{ activeEpisode.seasonNumber.toLocaleString('fa-IR') }} · {{ activeEpisode.episode.title }}
              </span>
              <button
                type="button"
                class="text-text-muted hover:text-accent transition-colors"
                @click="activeEpisode = null"
              >
                بازگشت به پیش‌نمایش
              </button>
            </div>

            <VideoPlayer
              :key="playerKey"
              :src="activeVideoUrl"
              :title="activeVideoTitle"
              :backdrop="movie.backdrop"
              :subtitles="movieSubtitles"
              @progress="(p: number | undefined) => userStore.addToHistory(movie.id, p)"
            />

            <div class="flex flex-wrap items-center gap-3 mt-4">
              <button
                class="inline-flex items-center gap-2 bg-accent hover:bg-accent-hover text-white font-vazir font-bold px-6 py-2.5 rounded-lg transition-colors text-sm"
                @click="userStore.addToHistory(movie.id)"
              >
                <svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                  <path d="M8 5v14l11-7z" />
                </svg>
                پخش
              </button>

              <button
                :class="[
                  'inline-flex items-center gap-2 font-vazir font-semibold px-6 py-2.5 rounded-lg border transition-colors text-sm',
                  userStore.isInWatchlist(movie.id)
                    ? 'bg-white/10 border-accent text-accent'
                    : 'bg-bg-card border-white/20 text-text-primary hover:border-accent hover:text-accent'
                ]"
                @click="userStore.toggleWatchlist(movie.id)"
              >
                <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                  <path v-if="userStore.isInWatchlist(movie.id)" d="M19 13H5v-2h14v2z" />
                  <path v-else d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z" />
                </svg>
                {{ userStore.isInWatchlist(movie.id) ? 'در لیست من' : 'افزودن به لیست' }}
              </button>

              <button
                type="button"
                class="inline-flex items-center gap-2 bg-bg-card hover:bg-bg-elevated border border-white/20 text-text-primary font-vazir px-4 py-2.5 rounded-lg transition-colors text-sm"
                aria-label="اشتراک‌گذاری"
                @click="shareMovie"
              >
                <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                  <path d="M18 16.08c-.76 0-1.44.3-1.96.77L8.91 12.7c.05-.23.09-.46.09-.7s-.04-.47-.09-.7l7.05-4.11c.54.5 1.25.81 2.04.81 1.66 0 3-1.34 3-3s-1.34-3-3-3-3 1.34-3 3c0 .24.04.47.09.7L8.04 9.81C7.5 9.31 6.79 9 6 9c-1.66 0-3 1.34-3 3s1.34 3 3 3c.79 0 1.5-.31 2.04-.81l7.12 4.16c-.05.21-.08.43-.08.65 0 1.61 1.31 2.92 2.92 2.92 1.61 0 2.92-1.31 2.92-2.92s-1.31-2.92-2.92-2.92z" />
                </svg>
                {{ shareFeedback || 'اشتراک' }}
              </button>
            </div>
          </div>

          <div class="w-full lg:w-80 shrink-0 space-y-5 font-vazir">
            <div class="flex flex-wrap items-center gap-3">
              <RatingBadge :score="movie.imdb.toFixed(1)" />
              <span class="text-text-secondary text-sm font-inter">{{ movie.year }}</span>
              <span class="text-text-secondary text-sm">{{ formatDuration(movie.duration) }}</span>
              <span v-if="movie.type === 'series'" class="text-accent text-sm font-semibold">
                {{ movie.seasons }} فصل · {{ movie.episodes }} قسمت
              </span>
            </div>

            <div class="flex flex-wrap gap-2">
              <GenreTag v-for="g in movie.genre" :key="g" :genre="g" />
            </div>

            <div>
              <h2 class="text-sm font-bold text-text-secondary mb-2">خلاصه داستان</h2>
              <p
                ref="synopsisEl"
                class="text-text-primary text-sm leading-relaxed transition-all"
                :class="{ 'line-clamp-3': !synopsisExpanded }"
              >
                {{ movie.synopsis_fa }}
              </p>
              <button
                v-if="synopsisCanExpand || synopsisExpanded"
                type="button"
                class="mt-2 inline-flex items-center gap-1 text-xs font-semibold text-accent hover:text-accent-hover transition-colors"
                @click="synopsisExpanded = !synopsisExpanded"
              >
                {{ synopsisExpanded ? 'نمایش کمتر' : 'نمایش بیشتر' }}
                <svg
                  width="14"
                  height="14"
                  viewBox="0 0 24 24"
                  fill="currentColor"
                  aria-hidden="true"
                  class="transition-transform duration-200"
                  :class="{ 'rotate-180': synopsisExpanded }"
                >
                  <path d="M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6z" />
                </svg>
              </button>
            </div>

            <div class="space-y-2 text-sm">
              <div class="flex gap-2">
                <span class="text-text-muted w-24 shrink-0">کارگردان:</span>
                <span class="text-text-primary">{{ movie.director }}</span>
              </div>
              <div class="flex gap-2">
                <span class="text-text-muted w-24 shrink-0">کشور:</span>
                <span class="text-text-primary">{{ movie.country }}</span>
              </div>
              <div class="flex gap-2">
                <span class="text-text-muted w-24 shrink-0">زبان:</span>
                <span class="text-text-primary">{{ movie.language }}</span>
              </div>
              <div class="flex gap-2">
                <span class="text-text-muted w-24 shrink-0">سال تولید:</span>
                <span class="text-text-primary font-inter">{{ movie.year }}</span>
              </div>
            </div>

            <div>
              <h2 class="text-sm font-bold text-text-secondary mb-3">بازیگران</h2>
              <div class="flex flex-wrap gap-2">
                <NuxtLink
                  v-for="actor in movie.cast"
                  :key="actor"
                  :to="{ path: '/search', query: { q: actor } }"
                  class="bg-bg-elevated border border-white/10 rounded-full px-3 py-1 text-xs text-text-secondary hover:text-text-primary hover:border-accent transition-colors"
                >
                  {{ actor }}
                </NuxtLink>
              </div>
            </div>
          </div>
        </div>

        <SeriesEpisodes
          v-if="movie.type === 'series'"
          class="mt-12"
          :movie-id="movie.id"
          :title="movie.title_fa"
          :seasons-count="movie.seasons"
          :episodes-count="movie.episodes"
          :default-duration="movie.duration"
          :fallback-video-url="movieVideoUrl"
          :season-list="movie.season_list"
          :subtitles="movieSubtitles"
          :active-season="activeEpisode?.seasonNumber"
          :active-episode-number="activeEpisode?.episode.number"
          @select-episode="onSelectEpisode"
        />

        <DownloadSection
          v-else
          class="mt-16"
          :title="movie.title_fa"
          :movie-id="movie.id"
          :duration="movie.duration"
          :type="movie.type"
          :video-url="movieVideoUrl"
          :sources="movie.download_links"
          :subtitles="movieSubtitles"
        />

        <div class="mt-12">
          <MovieRow
            label="فیلم‌های مشابه"
            :movies="similar"
            more-link="/movies"
          />
        </div>

        <!-- نظرات کاربران -->
        <div class="mt-12 font-vazir">
          <h2 class="text-xl font-bold text-text-primary mb-6">
            نظرات کاربران ({{ comments.length.toLocaleString('fa-IR') }})
          </h2>

          <div class="space-y-4">
            <div v-for="comment in comments" :key="comment.id" class="bg-bg-card rounded-xl p-5">
              <div class="flex items-start gap-3">
                <img
                  :src="comment.avatar || `https://picsum.photos/40/40?random=${comment.id}`"
                  :alt="`آواتار ${comment.user}`"
                  class="w-10 h-10 rounded-full object-cover shrink-0"
                />
                <div class="flex-1">
                  <div class="flex items-center gap-2 mb-1">
                    <span class="font-semibold text-sm text-text-primary">{{ comment.user }}</span>
                    <RatingBadge :score="comment.rating" />
                    <span class="text-text-muted text-xs me-auto">
                      {{ comment.date }}
                      <span v-if="comment.editedAt" class="text-[11px] opacity-75">(ویرایش شده)</span>
                    </span>
                  </div>
                  <p class="text-text-secondary text-sm leading-relaxed">{{ comment.text }}</p>

                  <!-- نمایش پاسخ مدیر سایت -->
                  <div
                    v-if="comment.adminReply"
                    class="mt-3 bg-accent/10 border-s-2 border-accent rounded-lg px-4 py-3 space-y-1"
                  >
                    <div class="flex items-center gap-2 text-xs">
                      <span class="bg-accent text-white font-bold px-2 py-0.5 rounded text-[10px]">پاسخ مدیر</span>
                      <span class="font-semibold text-text-primary">{{ comment.adminReply.adminName }}</span>
                      <span class="text-text-muted me-auto">{{ comment.adminReply.date }}</span>
                    </div>
                    <p class="text-xs sm:text-sm text-text-primary leading-relaxed whitespace-pre-line">
                      {{ comment.adminReply.text }}
                    </p>
                  </div>

                  <!-- دکمه‌ها و فرم پاسخ سریع مدیر -->
                  <div v-if="userStore.isAdmin" class="mt-3">
                    <div v-if="replyingCommentId !== comment.id" class="flex items-center gap-2">
                      <button
                        type="button"
                        class="text-xs font-semibold text-accent hover:text-accent-hover bg-accent/10 px-3 py-1 rounded-lg transition-colors"
                        @click="openAdminReply(comment)"
                      >
                        {{ comment.adminReply ? 'ویرایش پاسخ مدیر' : 'پاسخ به این نظر' }}
                      </button>
                      <button
                        v-if="comment.adminReply"
                        type="button"
                        class="text-xs text-red-400 hover:text-red-300 px-2 py-1 transition-colors"
                        @click="removeAdminReply(comment.id)"
                      >
                        حذف پاسخ
                      </button>
                    </div>

                    <form v-else class="mt-2 space-y-2" @submit.prevent="submitAdminReply(comment.id)">
                      <textarea
                        v-model="adminReplyText"
                        rows="2"
                        placeholder="پاسخ مدیریت به این نظر..."
                        class="w-full bg-bg-elevated border border-white/10 rounded-lg p-2.5 text-xs sm:text-sm text-text-primary placeholder:text-text-muted resize-none focus:outline-none focus:border-accent font-vazir"
                      />
                      <p v-if="adminReplyError" class="text-xs text-red-400">{{ adminReplyError }}</p>
                      <div class="flex items-center gap-2">
                        <button
                          type="submit"
                          :disabled="submittingReply"
                          class="text-xs font-bold bg-accent hover:bg-accent-hover disabled:opacity-50 text-white px-4 py-1.5 rounded-lg transition-colors"
                        >
                          {{ submittingReply ? 'در حال ثبت...' : 'ثبت پاسخ' }}
                        </button>
                        <button
                          type="button"
                          class="text-xs text-text-secondary hover:text-text-primary bg-white/10 px-3 py-1.5 rounded-lg transition-colors"
                          @click="cancelAdminReply"
                        >
                          انصراف
                        </button>
                      </div>
                    </form>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- فرم ثبت نظر -->
          <div class="mt-6 bg-bg-card rounded-xl p-5">
            <h3 class="font-bold text-sm mb-3 text-text-primary">نظر خود را بنویسید</h3>

            <div
              v-if="!userStore.isLoggedIn"
              class="flex flex-col sm:flex-row items-center justify-between gap-3 bg-bg-elevated rounded-lg p-4"
            >
              <p class="text-sm text-text-secondary">برای ثبت نظر ابتدا وارد حساب کاربری خود شوید.</p>
              <NuxtLink
                :to="{ path: '/login', query: { redirect: route.fullPath } }"
                class="bg-accent hover:bg-accent-hover text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors"
              >
                ورود به حساب
              </NuxtLink>
            </div>

            <form v-else class="space-y-3" @submit.prevent="submitComment">
              <div class="flex items-center gap-3 text-sm">
                <label for="comment-rating" class="text-text-secondary">امتیاز شما:</label>
                <select
                  id="comment-rating"
                  v-model.number="commentRating"
                  class="bg-bg-elevated border border-white/10 rounded-lg px-3 py-1.5 text-sm text-gold font-inter focus:outline-none focus:border-accent"
                >
                  <option v-for="n in 10" :key="n" :value="11 - n">{{ 11 - n }} / 10</option>
                </select>
              </div>

              <textarea
                v-model="commentText"
                class="w-full bg-bg-elevated border border-white/10 rounded-lg p-3 text-sm text-text-primary placeholder:text-text-muted resize-none focus:outline-none focus:border-accent h-24 font-vazir"
                placeholder="دیدگاه خود را درباره این فیلم بنویسید..."
              ></textarea>

              <p v-if="commentError" class="text-xs text-red-400">{{ commentError }}</p>
              <p v-if="commentSuccess" class="text-xs text-green-400" role="status">{{ commentSuccess }}</p>

              <button
                type="submit"
                :disabled="submittingComment"
                class="bg-accent hover:bg-accent-hover disabled:opacity-50 text-white font-bold text-sm px-5 py-2 rounded-lg transition-colors"
              >
                {{ submittingComment ? 'در حال ارسال...' : 'ارسال نظر' }}
              </button>
            </form>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { useMoviesStore, type EpisodeItem } from '../../stores/movies'
import { useUserStore } from '../../stores/user'
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const store = useMoviesStore()
const userStore = useUserStore()

await store.loadAll()

const movieId = computed(() => Number(route.params.id))
const movie = computed(() => store.getMovieById(movieId.value))
const comments = computed(() => store.getCommentsByMovieId(movieId.value))

const TEST_VIDEOS = [
  'https://vjs.zencdn.net/v/oceans.mp4',
  'https://media.w3.org/2010/05/sintel/trailer_hd.mp4',
  'https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4',
  'https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4',
  'https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4',
]

const movieVideoUrl = computed(() => {
  if (!movie.value) return TEST_VIDEOS[0]
  if (movie.value.video_url?.trim()) return movie.value.video_url.trim()
  return TEST_VIDEOS[movie.value.id % TEST_VIDEOS.length]
})

const activeEpisode = ref<{ seasonNumber: number; episode: EpisodeItem; videoUrl: string } | null>(null)

const activeVideoUrl = computed(() => activeEpisode.value?.videoUrl || movieVideoUrl.value)
const activeVideoTitle = computed(() => {
  if (!movie.value) return ''
  if (!activeEpisode.value) return movie.value.title_fa
  return `${movie.value.title_fa} - فصل ${activeEpisode.value.seasonNumber} ${activeEpisode.value.episode.title}`
})
const playerKey = computed(() =>
  activeEpisode.value
    ? `${movie.value?.id}-s${activeEpisode.value.seasonNumber}-e${activeEpisode.value.episode.number}`
    : `${movie.value?.id}`,
)

function onSelectEpisode(payload: { seasonNumber: number; episode: EpisodeItem; videoUrl: string }) {
  activeEpisode.value = payload
  if (movie.value) userStore.addToHistory(movie.value.id)
  if (import.meta.client) {
    window.scrollTo({ top: 220, behavior: 'smooth' })
  }
}

const movieSubtitles = computed(() => movie.value?.subtitles ?? [])

// ───────── اشتراک‌گذاری ─────────
const synopsisEl = ref<HTMLElement | null>(null)
const synopsisExpanded = ref(false)
const synopsisCanExpand = ref(false)

function checkSynopsisOverflow() {
  const el = synopsisEl.value
  if (!el) {
    synopsisCanExpand.value = false
    return
  }
  if (!synopsisExpanded.value) {
    synopsisCanExpand.value = el.scrollHeight > el.clientHeight + 2
  }
}
const shareFeedback = ref('')
async function shareMovie() {
  if (!import.meta.client || !movie.value) return
  const url = window.location.href
  try {
    if (navigator.share) {
      await navigator.share({ title: movie.value.title_fa, url })
      shareFeedback.value = 'به اشتراک گذاشته شد'
    } else if (navigator.clipboard) {
      await navigator.clipboard.writeText(url)
      shareFeedback.value = 'لینک کپی شد!'
    }
  } catch {
    return
  }
  setTimeout(() => (shareFeedback.value = ''), 2500)
}

// ───────── ثبت نظر ─────────
const commentText = ref('')
const commentRating = ref(9)
const commentError = ref('')
const commentSuccess = ref('')
const submittingComment = ref(false)

async function submitComment() {
  commentError.value = ''
  commentSuccess.value = ''
  if (commentText.value.trim().length < 3) {
    commentError.value = 'لطفاً حداقل ۳ کاراکتر بنویسید.'
    return
  }
  submittingComment.value = true
  try {
    await store.addComment(movieId.value, {
      userId: userStore.profile?.id,
      user: userStore.profile?.name || 'کاربر ایران‌نتفلیکس',
      avatar: userStore.profile?.avatar,
      rating: commentRating.value,
      text: commentText.value.trim(),
    })
    commentText.value = ''
    commentSuccess.value = 'نظر شما با موفقیت ثبت شد.'
    setTimeout(() => (commentSuccess.value = ''), 3000)
  } catch (e: any) {
    commentError.value = e?.message || 'خطا در ثبت نظر.'
  } finally {
    submittingComment.value = false
  }
}

// ───────── پاسخ مدیر به نظر کاربر ─────────
const replyingCommentId = ref<number | null>(null)
const adminReplyText = ref('')
const adminReplyError = ref('')
const submittingReply = ref(false)

function openAdminReply(comment: { id: number; adminReply?: { text: string } }) {
  replyingCommentId.value = comment.id
  adminReplyText.value = comment.adminReply?.text ?? ''
  adminReplyError.value = ''
}

function cancelAdminReply() {
  replyingCommentId.value = null
  adminReplyText.value = ''
  adminReplyError.value = ''
}

async function submitAdminReply(commentId: number) {
  adminReplyError.value = ''
  if (adminReplyText.value.trim().length < 2) {
    adminReplyError.value = 'متن پاسخ نمی‌تواند خالی باشد.'
    return
  }
  submittingReply.value = true
  try {
    await store.replyToComment(movieId.value, commentId, {
      adminName: userStore.profile?.name || 'مدیر سایت',
      text: adminReplyText.value.trim(),
    })
    cancelAdminReply()
  } catch (e: any) {
    adminReplyError.value = e?.message || 'خطا در ثبت پاسخ.'
  } finally {
    submittingReply.value = false
  }
}

async function removeAdminReply(commentId: number) {
  await store.deleteAdminReply(movieId.value, commentId)
}

onMounted(() => {
  store.loadComments(movieId.value)
  nextTick(checkSynopsisOverflow)
  window.addEventListener('resize', checkSynopsisOverflow)
})

onBeforeUnmount(() => {
  if (import.meta.client) {
    window.removeEventListener('resize', checkSynopsisOverflow)
  }
})

watch(movieId, (id) => {
  activeEpisode.value = null
  synopsisExpanded.value = false
  synopsisCanExpand.value = false
  if (import.meta.client && id) {
    store.loadComments(id)
    nextTick(checkSynopsisOverflow)
  }
})

const similar = computed(() => {
  if (!movie.value) return []
  return store.all
    .filter(m => m.id !== movie.value!.id && m.genre.some(g => movie.value!.genre.includes(g)))
    .slice(0, 10)
})

function formatDuration(min: number): string {
  const h = Math.floor(min / 60)
  const m = min % 60
  if (h === 0) return `${m} دقیقه`
  return `${h} ساعت${m > 0 ? ` و ${m} دقیقه` : ''}`
}
</script>
