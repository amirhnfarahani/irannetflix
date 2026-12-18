<!-- iranflix/pages/movies.vue -->
<template>
  <div class="pt-20 pb-12 px-4 md:px-8 max-w-screen-2xl mx-auto">
    <h1 class="text-2xl font-vazir font-bold text-text-primary mb-6">فیلم‌ها</h1>

    <div class="flex flex-col lg:flex-row gap-6">
      <FilterSidebar @filter-change="applyFilters" />

      <div class="flex-1">
        <p class="text-text-muted text-sm font-vazir mb-4">
          {{ filtered.length.toLocaleString('fa-IR') }} فیلم یافت شد
        </p>

        <div v-if="store.loading" class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-4 xl:grid-cols-6 gap-4">
          <SkeletonCard v-for="n in 12" :key="n" :delay="(n - 1) * 0.08" class="!w-full" />
        </div>

        <template v-else>
          <div v-if="pagedMovies.length" class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-4 xl:grid-cols-6 gap-4">
            <MovieCard
              v-for="movie in pagedMovies"
              :key="movie.id"
              :movie="movie"
              class="!w-full"
              @click="navigate"
              @play="navigate"
            />
          </div>

          <div v-else class="py-20 text-center">
            <div class="text-6xl mb-4">🎬</div>
            <h2 class="text-xl font-vazir font-bold text-text-primary mb-2">فیلمی یافت نشد</h2>
            <p class="text-text-muted font-vazir text-sm">فیلتر‌های خود را تغییر دهید</p>
          </div>

          <AppPagination v-model:current-page="currentPage" :total-pages="totalPages" />
        </template>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useMoviesStore, type Movie } from '../stores/movies'
import { useRouter } from 'vue-router'
import { ref, computed } from 'vue'

const store = useMoviesStore()
const router = useRouter()

const PAGE_SIZE = 12
const currentPage = ref(1)

interface Filters {
  genres: string[]
  yearFrom: number
  yearTo: number
  minImdb: number
  maxImdb: number
  type: 'all' | 'movie' | 'series'
  language: string
}

const activeFilters = ref<Filters>({
  genres: [],
  yearFrom: 1960,
  yearTo: new Date().getFullYear(),
  minImdb: 0,
  maxImdb: 10,
  type: 'movie',
  language: '',
})

const filtered = computed(() => {
  return store.all.filter(m => {
    if (m.type !== 'movie') return false
    if (activeFilters.value.genres.length && !activeFilters.value.genres.some(g => m.genre.includes(g))) return false
    if (m.year < activeFilters.value.yearFrom || m.year > activeFilters.value.yearTo) return false
    if (m.imdb < activeFilters.value.minImdb || m.imdb > activeFilters.value.maxImdb) return false
    if (activeFilters.value.language && m.language !== activeFilters.value.language) return false
    return true
  })
})

const totalPages = computed(() => Math.max(1, Math.ceil(filtered.value.length / PAGE_SIZE)))
const pagedMovies = computed(() => {
  const start = (currentPage.value - 1) * PAGE_SIZE
  return filtered.value.slice(start, start + PAGE_SIZE)
})

function applyFilters(f: Filters) {
  activeFilters.value = f
  currentPage.value = 1
}

function navigate(movie: Movie) {
  router.push(`/movie/${movie.id}`)
}

await store.loadAll()
</script>
