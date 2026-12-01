<!-- app.vue -->
<template>
  <div class="min-h-screen bg-bg-primary text-text-primary font-vazir transition-colors duration-200">
    <NuxtLayout>
      <NuxtPage />
    </NuxtLayout>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useUserStore } from './stores/user'
import { useMoviesStore } from './stores/movies'
import { useTheme } from './composables/useTheme'
import { useSettingsStore } from './stores/settings'

const userStore = useUserStore()
const moviesStore = useMoviesStore()
const { initTheme } = useTheme()
const settingsStore = useSettingsStore()

onMounted(() => {
  initTheme()
  settingsStore.loadSettings()
  userStore.restoreSession()
  // اعمال تغییرات پنل ادمین (افزودن/ویرایش/حذف فیلم) روی صفحات عمومی
  moviesStore.initClient()
})
</script>
