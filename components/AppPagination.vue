<!-- iranflix/components/AppPagination.vue — کامپوننت صفحه‌بندی قابل استفاده مجدد -->
<template>
  <nav
    v-if="totalPages > 1"
    class="mt-10 flex flex-wrap items-center justify-center gap-2 font-vazir"
    aria-label="صفحه‌بندی"
  >
    <button
      type="button"
      class="px-3.5 py-2 rounded-lg text-sm bg-bg-card border border-white/10 text-text-secondary hover:border-accent hover:text-text-primary disabled:opacity-40 disabled:pointer-events-none transition-colors"
      :disabled="currentPage <= 1"
      @click="go(currentPage - 1)"
    >
      قبلی
    </button>

    <template v-for="(item, idx) in visiblePages" :key="idx">
      <span v-if="item === '...'" class="px-2 text-text-muted select-none">…</span>
      <button
        v-else
        type="button"
        class="min-w-[38px] h-[38px] px-2.5 rounded-lg text-sm font-medium border transition-colors"
        :class="
          item === currentPage
            ? 'bg-accent border-accent text-white font-bold'
            : 'bg-bg-card border-white/10 text-text-secondary hover:border-accent hover:text-text-primary'
        "
        :aria-current="item === currentPage ? 'page' : undefined"
        @click="go(item)"
      >
        {{ item.toLocaleString('fa-IR') }}
      </button>
    </template>

    <button
      type="button"
      class="px-3.5 py-2 rounded-lg text-sm bg-bg-card border border-white/10 text-text-secondary hover:border-accent hover:text-text-primary disabled:opacity-40 disabled:pointer-events-none transition-colors"
      :disabled="currentPage >= totalPages"
      @click="go(currentPage + 1)"
    >
      بعدی
    </button>
  </nav>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  currentPage: number
  totalPages: number
}>()

const emit = defineEmits<{
  'update:currentPage': [page: number]
}>()

const visiblePages = computed<(number | '...')[]>(() => {
  const total = props.totalPages
  const cur = props.currentPage
  if (total <= 7) {
    return Array.from({ length: total }, (_, i) => i + 1)
  }
  const pages: (number | '...')[] = [1]
  if (cur > 3) pages.push('...')
  const start = Math.max(2, cur - 1)
  const end = Math.min(total - 1, cur + 1)
  for (let i = start; i <= end; i++) pages.push(i)
  if (cur < total - 2) pages.push('...')
  pages.push(total)
  return pages
})

function go(page: number) {
  if (page < 1 || page > props.totalPages || page === props.currentPage) return
  emit('update:currentPage', page)
  if (import.meta.client) {
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }
}
</script>
