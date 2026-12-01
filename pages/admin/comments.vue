<!-- pages/admin/comments.vue — مدیریت و پاسخ به نظرات کاربران در پنل مدیر -->
<template>
  <div class="space-y-5">
    <div class="flex flex-wrap items-center justify-between gap-3">
      <div>
        <h1 class="text-2xl font-bold">مدیریت نظرات کاربران</h1>
        <p class="text-sm text-text-muted mt-1">{{ formatNum(filtered.length) }} نظر</p>
      </div>

      <div class="flex items-center gap-2">
        <button
          v-for="tab in tabs"
          :key="tab.value"
          type="button"
          class="text-xs font-semibold px-3.5 py-2 rounded-lg border transition-colors"
          :class="
            filterStatus === tab.value
              ? 'bg-accent border-accent text-white'
              : 'bg-bg-card border-white/10 text-text-secondary hover:border-accent'
          "
          @click="filterStatus = tab.value"
        >
          {{ tab.label }}
        </button>
      </div>
    </div>

    <div
      v-if="notice.text"
      class="rounded-lg px-4 py-3 text-sm border"
      :class="notice.ok ? 'bg-green-500/10 border-green-500/30 text-green-400' : 'bg-red-500/10 border-red-500/30 text-red-400'"
      role="status"
    >
      {{ notice.text }}
    </div>

    <ul v-if="filtered.length" class="space-y-4">
      <li
        v-for="row in filtered"
        :key="`${row.comment.movieId}-${row.comment.id}`"
        class="bg-bg-card rounded-xl p-4 border border-white/5 space-y-3"
      >
        <div class="flex items-start gap-4">
          <NuxtLink v-if="row.movie" :to="`/movie/${row.movie.id}`" class="shrink-0">
            <img
              :src="row.movie.poster"
              :alt="row.movie.title_fa"
              loading="lazy"
              class="w-12 h-16 rounded-lg object-cover bg-bg-elevated"
            />
          </NuxtLink>

          <div class="flex-1 min-w-0">
            <div class="flex flex-wrap items-center gap-2 text-xs">
              <span class="font-bold text-sm text-text-primary">{{ row.comment.user }}</span>
              <span class="text-text-muted">درباره</span>
              <NuxtLink
                v-if="row.movie"
                :to="`/movie/${row.movie.id}`"
                class="font-semibold text-accent hover:text-accent-hover truncate"
              >
                {{ row.movie.title_fa }}
              </NuxtLink>
              <RatingBadge :score="row.comment.rating" />
              <span class="text-text-muted me-auto">{{ row.comment.date }}</span>
            </div>

            <p class="text-sm text-text-secondary leading-relaxed mt-2 whitespace-pre-line">
              {{ row.comment.text }}
            </p>

            <!-- پاسخ ثبت‌شده -->
            <div
              v-if="row.comment.adminReply && replyingKey !== `${row.comment.movieId}-${row.comment.id}`"
              class="mt-3 bg-accent/10 border-s-2 border-accent rounded-lg px-3.5 py-2.5 space-y-1"
            >
              <div class="flex items-center gap-2 text-xs">
                <span class="bg-accent text-white font-bold px-2 py-0.5 rounded text-[10px]">پاسخ مدیر</span>
                <span class="font-semibold text-text-primary">{{ row.comment.adminReply.adminName }}</span>
                <span class="text-text-muted me-auto">{{ row.comment.adminReply.date }}</span>
              </div>
              <p class="text-xs sm:text-sm text-text-primary leading-relaxed whitespace-pre-line">
                {{ row.comment.adminReply.text }}
              </p>
            </div>

            <!-- فرم پاسخ ادمین -->
            <form
              v-if="replyingKey === `${row.comment.movieId}-${row.comment.id}`"
              class="mt-3 space-y-2"
              @submit.prevent="saveReply(row.comment)"
            >
              <textarea
                v-model="replyText"
                rows="3"
                placeholder="پاسخ خود را به این کاربر بنویسید..."
                class="w-full bg-bg-elevated border border-white/10 rounded-lg p-3 text-sm text-text-primary placeholder:text-text-muted resize-none focus:outline-none focus:border-accent font-vazir"
              />
              <div class="flex items-center gap-2">
                <button
                  type="submit"
                  class="text-xs font-bold bg-accent hover:bg-accent-hover text-white px-4 py-2 rounded-lg transition-colors"
                >
                  ذخیره پاسخ
                </button>
                <button
                  type="button"
                  class="text-xs bg-white/10 hover:bg-white/20 text-text-secondary px-3 py-2 rounded-lg transition-colors"
                  @click="replyingKey = null"
                >
                  انصراف
                </button>
              </div>
            </form>

            <!-- اکشن‌ها -->
            <div v-else class="flex flex-wrap items-center gap-2 mt-3">
              <button
                type="button"
                class="text-xs font-semibold px-3 py-1.5 rounded-lg bg-accent/15 text-accent hover:bg-accent/25 transition-colors"
                @click="startReply(row.comment)"
              >
                {{ row.comment.adminReply ? 'ویرایش پاسخ' : 'پاسخ دادن' }}
              </button>
              <button
                v-if="row.comment.adminReply"
                type="button"
                class="text-xs px-3 py-1.5 rounded-lg bg-white/10 hover:bg-white/20 text-text-secondary transition-colors"
                @click="removeReply(row.comment)"
              >
                حذف پاسخ
              </button>
              <button
                type="button"
                class="text-xs px-3 py-1.5 rounded-lg bg-red-500/15 text-red-400 hover:bg-red-500/25 transition-colors me-auto"
                @click="toDelete = row.comment"
              >
                حذف نظر
              </button>
            </div>
          </div>
        </div>
      </li>
    </ul>

    <div v-else class="bg-bg-card rounded-xl p-10 text-center border border-white/5">
      <p class="text-4xl mb-3">💬</p>
      <p class="text-text-secondary">نظری در این بخش وجود ندارد.</p>
    </div>

    <ConfirmDialog
      :open="!!toDelete"
      title="حذف نظر کاربر"
      message="آیا از حذف این نظر مطمئن هستید؟"
      confirm-text="حذف"
      danger
      @confirm="confirmDelete"
      @cancel="toDelete = null"
    />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useHead } from 'nuxt/app'
import { useMoviesStore, type MovieComment } from '../../stores/movies'
import { useUserStore } from '../../stores/user'
import { formatNum } from '../../utils/format'

definePageMeta({ layout: 'panel', middleware: 'admin' })
useHead({ title: 'مدیریت نظرات - ایران‌نتفلیکس' })

const moviesStore = useMoviesStore()
const userStore = useUserStore()

await moviesStore.ensureReady()
await moviesStore.loadUserComments()
onMounted(() => { moviesStore.loadUserComments() })

const filterStatus = ref<'all' | 'unanswered' | 'answered'>('all')
const tabs = [
  { value: 'all' as const, label: 'همه' },
  { value: 'unanswered' as const, label: 'بدون پاسخ' },
  { value: 'answered' as const, label: 'پاسخ داده‌شده' },
]

const replyingKey = ref<string | null>(null)
const replyText = ref('')
const toDelete = ref<MovieComment | null>(null)
const notice = reactive({ ok: true, text: '' })

function flash(ok: boolean, text: string) {
  notice.ok = ok
  notice.text = text
  setTimeout(() => (notice.text = ''), 3500)
}

const rows = computed(() =>
  moviesStore.allUserComments.map((comment) => ({
    comment,
    movie: moviesStore.getMovieById(comment.movieId),
  })),
)

const filtered = computed(() => {
  if (filterStatus.value === 'unanswered') return rows.value.filter((r) => !r.comment.adminReply)
  if (filterStatus.value === 'answered') return rows.value.filter((r) => !!r.comment.adminReply)
  return rows.value
})

function startReply(c: MovieComment) {
  replyingKey.value = `${c.movieId}-${c.id}`
  replyText.value = c.adminReply?.text ?? ''
}

async function saveReply(c: MovieComment) {
  if (replyText.value.trim().length < 2) {
    flash(false, 'لطفاً متن پاسخ را وارد کنید.')
    return
  }
  await moviesStore.replyToComment(c.movieId, c.id, {
    adminName: userStore.profile?.name || 'مدیر سایت',
    text: replyText.value.trim(),
  })
  replyingKey.value = null
  flash(true, 'پاسخ مدیریت ثبت شد.')
}

async function removeReply(c: MovieComment) {
  await moviesStore.deleteAdminReply(c.movieId, c.id)
  flash(true, 'پاسخ مدیریت حذف شد.')
}

async function confirmDelete() {
  if (!toDelete.value) return
  await moviesStore.deleteComment(toDelete.value.movieId, toDelete.value.id)
  toDelete.value = null
  flash(true, 'نظر کاربر حذف شد.')
}
</script>
