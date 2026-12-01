<!-- components/PanelMovieCard.vue — کارت ساده‌ی فیلم برای صفحات پنل -->
<template>
  <div class="group bg-bg-card rounded-xl overflow-hidden border border-white/5 hover:border-white/15 transition-colors">
    <NuxtLink :to="`/movie/${movie.id}`" class="block relative aspect-[2/3] bg-bg-elevated overflow-hidden">
      <Transition name="fade">
        <div
          v-if="!imageLoaded"
          class="absolute inset-0 flex items-center justify-center pointer-events-none select-none z-[1] overflow-hidden"
          aria-hidden="true"
        >
          <ContentLoader :width="200" :height="300" :speed="1.5" class="absolute inset-0">
            <rect x="0" y="0" rx="8" ry="8" width="200" height="300" />
          </ContentLoader>
          <span class="relative font-inter font-extrabold text-xs tracking-wider lowercase opacity-20">
            <span class="text-accent">netflix</span> <span class="text-text-primary">iran</span>
          </span>
        </div>
      </Transition>

      <img
        ref="imgRef"
        :src="movie.poster"
        :alt="movie.title_fa"
        loading="lazy"
        class="w-full h-full object-cover group-hover:scale-105 transition-all duration-500"
        :class="imageLoaded ? 'opacity-100' : 'opacity-0'"
        @load="imageLoaded = true"
        @error="imageLoaded = true"
      />
      <div v-if="progress !== undefined" class="absolute inset-x-0 bottom-0 h-1 bg-white/20 z-10">
        <div class="h-full bg-accent" :style="{ width: `${progress}%` }" />
      </div>
    </NuxtLink>

    <div class="p-3 space-y-1">
      <NuxtLink :to="`/movie/${movie.id}`" class="block text-sm font-semibold truncate hover:text-accent transition-colors">
        {{ movie.title_fa }}
      </NuxtLink>
      <slot />
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import type { Movie } from '../stores/movies'

defineProps<{
  movie: Movie
  progress?: number
}>()

const imgRef = ref<HTMLImageElement | null>(null)
const imageLoaded = ref(false)

onMounted(() => {
  if (imgRef.value?.complete && imgRef.value.naturalWidth > 0) {
    imageLoaded.value = true
  }
})
</script>
