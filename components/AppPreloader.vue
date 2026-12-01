<!-- components/AppPreloader.vue — صفحه بارگذاری سینمایی به سبک Vue Content Loader -->
<template>
  <Transition name="preloader-fade">
    <div
      v-if="visible"
      class="fixed inset-0 z-[200] bg-bg-primary overflow-hidden select-none"
      role="status"
      aria-label="در حال بارگذاری سایت"
    >
      <!-- نوار بالا (Navbar) مطابق ساختار واقعی سایت -->
      <div class="border-b border-white/5 bg-bg-primary/90">
        <div class="max-w-screen-2xl mx-auto px-4 md:px-8 h-16 flex items-center justify-between gap-4">
          <div class="flex items-center gap-6">
            <div class="w-32 h-7 rounded-lg overflow-hidden">
              <ContentLoader :width="128" :height="28" :speed="1.4">
                <rect x="0" y="0" rx="6" ry="6" width="128" height="28" />
              </ContentLoader>
            </div>
            <div class="hidden md:flex items-center gap-4">
              <div v-for="i in 3" :key="i" class="w-14 h-4 rounded-md overflow-hidden">
                <ContentLoader :width="56" :height="16" :speed="1.4" :delay="i * 0.08">
                  <rect x="0" y="0" rx="5" ry="5" width="56" height="16" />
                </ContentLoader>
              </div>
            </div>
          </div>

          <div class="flex items-center gap-3">
            <div class="w-9 h-9 rounded-full overflow-hidden">
              <ContentLoader :width="36" :height="36" :speed="1.4">
                <circle cx="18" cy="18" r="18" />
              </ContentLoader>
            </div>
            <div class="w-9 h-9 rounded-full overflow-hidden">
              <ContentLoader :width="36" :height="36" :speed="1.4" :delay="0.1">
                <circle cx="18" cy="18" r="18" />
              </ContentLoader>
            </div>
            <div class="hidden sm:block w-24 h-9 rounded-lg overflow-hidden">
              <ContentLoader :width="96" :height="36" :speed="1.4" :delay="0.18">
                <rect x="0" y="0" rx="8" ry="8" width="96" height="36" />
              </ContentLoader>
            </div>
          </div>
        </div>
      </div>

      <div class="max-w-screen-2xl mx-auto px-4 md:px-10 pt-5 space-y-8">
        <!-- کادر هیرو با ساختار واقعی (متن راست + پوستر چپ + نوار بندانگشتی پایین) -->
        <div class="relative w-full h-[54vh] min-h-[340px] max-h-[520px] rounded-2xl overflow-hidden border border-white/5 bg-bg-card">
          <!-- موج پس‌زمینه -->
          <div class="absolute inset-0 opacity-85">
            <ContentLoader :width="1200" :height="500" :speed="1.8">
              <rect x="0" y="0" rx="0" ry="0" width="1200" height="500" />
            </ContentLoader>
          </div>

          <!-- هاله ملایم سینمایی -->
          <div class="absolute inset-0 bg-gradient-to-t from-bg-primary via-transparent to-accent/5 pointer-events-none" />

          <!-- واترمارک کم‌رنگ netflix iran وسط کادر هیرو -->
          <div class="absolute inset-0 flex items-center justify-center pointer-events-none">
            <span class="font-inter font-extrabold text-2xl sm:text-4xl tracking-[0.2em] lowercase opacity-20 animate-pulse">
              <span class="text-accent">netflix</span> <span class="text-text-primary">iran</span>
            </span>
          </div>

          <!-- اسکلتون محتوای داخلی هیرو -->
          <div class="relative z-10 h-full p-6 md:p-10 flex items-end justify-between gap-8">
            <div class="w-full max-w-xl space-y-3.5">
              <!-- برچسب‌ها -->
              <div class="flex items-center gap-2">
                <div class="w-20 h-6 rounded-full overflow-hidden">
                  <ContentLoader :width="80" :height="24" :speed="1.4">
                    <rect x="0" y="0" rx="12" ry="12" width="80" height="24" />
                  </ContentLoader>
                </div>
                <div class="w-14 h-6 rounded-full overflow-hidden">
                  <ContentLoader :width="56" :height="24" :speed="1.4" :delay="0.08">
                    <rect x="0" y="0" rx="12" ry="12" width="56" height="24" />
                  </ContentLoader>
                </div>
                <div class="w-16 h-6 rounded-full overflow-hidden">
                  <ContentLoader :width="64" :height="24" :speed="1.4" :delay="0.16">
                    <rect x="0" y="0" rx="12" ry="12" width="64" height="24" />
                  </ContentLoader>
                </div>
              </div>

              <!-- عنوان -->
              <div class="w-3/4 h-10 rounded-xl overflow-hidden">
                <ContentLoader :width="360" :height="40" :speed="1.4" :delay="0.1">
                  <rect x="0" y="0" rx="10" ry="10" width="360" height="40" />
                </ContentLoader>
              </div>

              <!-- خطوط خلاصه داستان -->
              <div class="space-y-2">
                <div class="w-full h-3.5 rounded-md overflow-hidden">
                  <ContentLoader :width="480" :height="14" :speed="1.4" :delay="0.15">
                    <rect x="0" y="0" rx="4" ry="4" width="480" height="14" />
                  </ContentLoader>
                </div>
                <div class="w-4/5 h-3.5 rounded-md overflow-hidden">
                  <ContentLoader :width="380" :height="14" :speed="1.4" :delay="0.22">
                    <rect x="0" y="0" rx="4" ry="4" width="380" height="14" />
                  </ContentLoader>
                </div>
              </div>

              <!-- دکمه‌های پخش و لیست من -->
              <div class="flex items-center gap-3 pt-1">
                <div class="w-36 h-11 rounded-xl overflow-hidden">
                  <ContentLoader :width="144" :height="44" :speed="1.4" :delay="0.25">
                    <rect x="0" y="0" rx="10" ry="10" width="144" height="44" />
                  </ContentLoader>
                </div>
                <div class="w-32 h-11 rounded-xl overflow-hidden">
                  <ContentLoader :width="128" :height="44" :speed="1.4" :delay="0.32">
                    <rect x="0" y="0" rx="10" ry="10" width="128" height="44" />
                  </ContentLoader>
                </div>
              </div>
            </div>

            <!-- کارت پوستر شناور در دسکتاپ -->
            <div class="hidden lg:block relative w-44 xl:w-52 aspect-[2/3] rounded-2xl overflow-hidden border border-white/10 shrink-0 shadow-2xl">
              <ContentLoader :width="200" :height="300" :speed="1.5" :delay="0.2">
                <rect x="0" y="0" rx="16" ry="16" width="200" height="300" />
              </ContentLoader>
              <div class="absolute inset-0 flex items-center justify-center pointer-events-none">
                <span class="font-inter font-extrabold text-xs tracking-wider lowercase opacity-20">
                  <span class="text-accent">netflix</span> <span class="text-text-primary">iran</span>
                </span>
              </div>
            </div>
          </div>
        </div>

        <!-- ردیف کارت‌های فیلم با موج پلکانی از راست به چپ -->
        <div class="space-y-4">
          <div class="flex items-center justify-between">
            <div class="w-44 h-6 rounded-lg overflow-hidden">
              <ContentLoader :width="176" :height="24" :speed="1.4">
                <rect x="0" y="0" rx="6" ry="6" width="176" height="24" />
              </ContentLoader>
            </div>
            <div class="w-20 h-4 rounded-md overflow-hidden">
              <ContentLoader :width="80" :height="16" :speed="1.4" :delay="0.1">
                <rect x="0" y="0" rx="4" ry="4" width="80" height="16" />
              </ContentLoader>
            </div>
          </div>

          <div class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-5 lg:grid-cols-6 gap-4">
            <SkeletonCard v-for="n in 6" :key="n" :delay="(n - 1) * 0.1" class="!w-full" />
          </div>
        </div>
      </div>
    </div>
  </Transition>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'

const visible = ref(true)

onMounted(() => {
  const hide = () => {
    setTimeout(() => {
      visible.value = false
    }, 500)
  }

  if (document.readyState === 'complete') {
    hide()
  } else {
    window.addEventListener('load', hide, { once: true })
    setTimeout(() => {
      visible.value = false
    }, 1700)
  }
})
</script>

<style scoped>
.preloader-fade-leave-active {
  transition: opacity 0.45s cubic-bezier(0.4, 0, 0.2, 1);
}
.preloader-fade-leave-to {
  opacity: 0;
}
</style>
