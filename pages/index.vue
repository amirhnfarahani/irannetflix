<!-- iranflix/pages/index.vue -->
<template>
  <div>
    <div v-if="store.loading" class="w-full h-[88vh] min-h-[560px] skeleton"></div>
    <HeroSection v-else-if="heroMovies.length" :movies="heroMovies" />

    <div class="mt-4 space-y-2">
      <MovieRow
        v-for="(label, key) in rowLabels"
        :key="key"
        :label="label"
        :movies="store.rows[key] ?? []"
        :loading="store.loading"
        :more-link="key === 'popular_series' ? '/series' : '/movies'"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useHead } from 'nuxt/app'
import { useMoviesStore } from '../stores/movies'

const store = useMoviesStore()
const rowLabels: Record<string, string> = {
  cinema_now: 'در حال پخش در سینماها',
  popular_series: 'سریال‌های پرطرفدار',
  iranian_top: 'فیلم‌های ایرانی برتر',
  suggested: 'پیشنهاد ما برای شما',
  new: 'جدیدترین‌ها',
}

await store.loadAll()

const heroMovies = computed(() => {
  const featured = store.all.filter((m) => m.category.includes('featured'))
  if (featured.length >= 3) return featured.slice(0, 5)
  const rest = store.all.filter((m) => !featured.some((f) => f.id === m.id))
  return [...featured, ...rest].slice(0, 5)
})

useHead({ title: 'ایران‌نتفلیکس - تماشای آنلاین بهترین فیلم و سریال' })
</script>
