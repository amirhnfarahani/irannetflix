<!-- iranflix/pages/panel/comments.vue — مدیریت نظرات ثبت‌شده توسط کاربر -->
<template>
  <div class="space-y-5">
    <div class="flex flex-wrap items-center justify-between gap-3">
      <div>
        <h1 class="text-2xl font-bold">نظرات من</h1>
        <p class="text-sm text-text-muted mt-1">{{ formatNum(rows.length) }} نظر ثبت شده</p>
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

    <ul v-if="rows.length" class="space-y-4">
      <li
        v-for="row in rows"
        :key="row.comment.id"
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
          <div v-else class="w-12 h-16 rounded-lg bg-bg-elevated shrink-0" />

          <div class="flex-1 min-w-0">
            <div class="flex flex-wrap items-center gap-2">
              <NuxtLink
                v-if="row.movie"
                :to="`/movie/${row.movie.id}`"
                class="font-bold text-sm text-text-primary hover:text-accent transition-colors truncate"
              >
                {{ row.movie.title_fa }}
              </NuxtLink>
              <span v-else class="font-bold text-sm text-text-muted">فیلم حذف شده است</span>

              <RatingBadge :score="row.comment.rating" />

              <span class="text-xs text-text-muted me-auto">
                {{ row.comment.date }}
                <span v-if="row.comment.editedAt" class="opacity-75">(ویرایش شده)</span>
              </span>
            </div>

            <!-- حالت عادی نمایش نظر -->
            <template v-if="editingId !== row.comment.id">
              <p class="text-sm text-text-secondary leading-relaxed mt-2 whitespace-pre-line">
                {{ row.comment.text }}
              </p>

              <div
                v-if="row.comment.adminReply"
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

              <div class="flex items-center gap-2 mt-3">
                <button
                  type="button"
                  class="text-xs px-3 py-1.5 rounded-lg bg-white/10 hover:bg-white/20 text-text-primary transition-colors"
                  @click="startEdit(row.comment)"
                >
                  ویرایش
                </button>
                <button
                  type="button"
                  class="text-xs px-3 py-1.5 rounded-lg bg-red-500/15 text-red-400 hover:bg-red-500/25 transition-colors"
                  @click="toDelete = row.comment"
                >
                  حذف
                </button>
              </div>
            </template>

            <!-- حالت ویرایش نظر -->
            <form v-else class="mt-3 space-y-3" @submit.prevent="saveEdit(row.comment)">
              <div class="flex items-center gap-3 text-xs">
                <label :for="`edit-rating-${row.comment.id}`" class="text-text-secondary">امتیاز:</label>
                <select
                  :id="`edit-rating-${row.comment.id}`"
                  v-model.number="editRating"
                  class="bg-bg-elevated border border-white/10 rounded-lg px-2.5 py-1 text-xs text-gold font-inter focus:outline-none focus:border-accent"
                >
                  <option v-for="n in 10" :key="n" :value="11 - n">{{ 11 - n }} / 10</option>
                </select>
              </div>

              <textarea
                v-model="editText"
                rows="3"
                class="w-full bg-bg-elevated border border-white/10 rounded-lg p-3 text-sm text-text-primary placeholder:text-text-muted resize-none focus:outline-none focus:border-accent font-vazir"
                placeholder="متن نظر شما..."
              />

              <p v-if="editError" class="text-xs text-red-400">{{ editError }}</p>

              <div class="flex items-center gap-2">
                <button
                  type="submit"
                  :disabled="saving"
                  class="text-xs font-bold px-4 py-1.5 rounded-lg bg-accent hover:bg-accent-hover disabled:opacity-50 text-white transition-colors"
                >
                  {{ saving ? 'در حال ذخیره...' : 'ذخیره تغییرات' }}
                </button>
                <button
                  type="button"
                  class="text-xs px-3 py-1.5 rounded-lg bg-white/10 hover:bg-white/20 text-text-secondary transition-colors"
                  @click="cancelEdit"
                >
                  انصراف
                </button>
              </div>
            </form>
          </div>
        </div>
      </li>
    </ul>

    <div v-else class="bg-bg-card rounded-xl p-10 text-center border border-white/5 space-y-3">
      <p class="text-4xl">💬</p>
      <p class="text-text-secondary">هنوز نظری برای فیلم‌ها ثبت نکرده‌اید.</p>
      <NuxtLink
        to="/movies"
        class="inline-block text-sm font-bold text-accent hover:text-accent-hover transition-colors"
      >
        مشاهده فیلم‌ها و ثبت اولین نظر
      </NuxtLink>
    </div>

    <ConfirmDialog
      :open="!!toDelete"
      title="حذف نظر"
      message="آیا از حذف این نظر مطمئن هستید؟ این عمل قابل بازگشت نیست."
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
import { useUserStore } from '../../stores/user'
import { useMoviesStore, type MovieComment } from '../../stores/movies'
import { formatNum } from '../../utils/format'

definePageMeta({ layout: 'panel', middleware: 'auth' })
useHead({ title: 'نظرات من - ایران‌نتفلیکس' })

const userStore = useUserStore()
const moviesStore = useMoviesStore()

await moviesStore.ensureReady()
await moviesStore.loadUserComments()
onMounted(() => { moviesStore.loadUserComments() })

const editingId = ref<number | null>(null)
const editText = ref('')
const editRating = ref(9)
const editError = ref('')
const saving = ref(false)
const toDelete = ref<MovieComment | null>(null)
const notice = reactive({ ok: true, text: '' })

function flash(ok: boolean, text: string) {
  notice.ok = ok
  notice.text = text
  setTimeout(() => (notice.text = ''), 3500)
}

const rows = computed(() => {
  const list = moviesStore.getCommentsByUser(userStore.profile?.id, userStore.profile?.name)
  return list.map((comment) => ({
    comment,
    movie: moviesStore.getMovieById(comment.movieId),
  }))
})

function startEdit(c: MovieComment) {
  editingId.value = c.id
  editText.value = c.text
  editRating.value = c.rating
  editError.value = ''
}

function cancelEdit() {
  editingId.value = null
  editText.value = ''
  editError.value = ''
}

async function saveEdit(c: MovieComment) {
  editError.value = ''
  if (editText.value.trim().length < 3) {
    editError.value = 'متن نظر باید حداقل ۳ کاراکتر باشد.'
    return
  }
  saving.value = true
  try {
    await moviesStore.updateComment(c.movieId, c.id, {
      rating: editRating.value,
      text: editText.value.trim(),
    })
    editingId.value = null
    flash(true, 'نظر شما با موفقیت ویرایش شد.')
  } catch (e: any) {
    editError.value = e?.message || 'خطا در ویرایش نظر.'
  } finally {
    saving.value = false
  }
}

async function confirmDelete() {
  if (!toDelete.value) return
  try {
    await moviesStore.deleteComment(toDelete.value.movieId, toDelete.value.id)
    if (editingId.value === toDelete.value.id) cancelEdit()
    flash(true, 'نظر شما حذف شد.')
  } catch (e: any) {
    flash(false, e?.message || 'خطا در حذف نظر.')
  } finally {
    toDelete.value = null
  }
}
</script>
