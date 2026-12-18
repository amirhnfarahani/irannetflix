<!-- components/SkeletonCard.vue -->
<template>
  <div class="flex-shrink-0 w-40 md:w-48 rounded-xl overflow-hidden">
    <div class="relative aspect-[2/3] rounded-xl overflow-hidden border border-white/5 bg-bg-card">
      <ContentLoader :width="200" :height="300" :speed="1.5" :delay="delay">
        <rect x="0" y="0" rx="12" ry="12" width="200" height="300" />
      </ContentLoader>
      <div class="absolute inset-0 flex items-center justify-center select-none pointer-events-none">
        <span class="font-inter font-extrabold text-xs sm:text-sm tracking-wider lowercase opacity-20">
          <span class="text-accent">netflix</span> <span class="text-text-primary">iran</span>
        </span>
      </div>
    </div>
    <div class="mt-2.5 space-y-1.5 px-0.5">
      <div class="h-3.5 w-4/5 rounded overflow-hidden">
        <ContentLoader :width="160" :height="14" :speed="1.5" :delay="delay + 0.08">
          <rect x="0" y="0" rx="4" ry="4" width="160" height="14" />
        </ContentLoader>
      </div>
      <div class="h-3 w-1/2 rounded overflow-hidden">
        <ContentLoader :width="100" :height="12" :speed="1.5" :delay="delay + 0.14">
          <rect x="0" y="0" rx="4" ry="4" width="100" height="12" />
        </ContentLoader>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
withDefaults(defineProps<{ delay?: number }>(), { delay: 0 })
</script>
