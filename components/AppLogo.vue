<!-- components/AppLogo.vue — نمایش لوگوی سفارشی (تصویر) یا لوگوی متنی پیش‌فرض -->
<template>
  <span class="inline-flex items-center gap-1 shrink-0 select-none">
    <img
      v-if="settings.logoUrl"
      :src="settings.logoUrl"
      alt="لوگوی ایران‌نتفلیکس"
      :style="{ height: `${computedHeight}px` }"
      class="w-auto max-w-[180px] object-contain"
    />
    <template v-else>
      <span :class="['text-accent font-inter font-extrabold tracking-tight', textSizeClass]">
        {{ settings.logoPrimaryText }}
      </span>
      <span :class="['font-inter font-extrabold tracking-tight transition-colors', textSizeClass, secondaryClass]">
        {{ settings.logoSecondaryText }}
      </span>
    </template>
  </span>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useSettingsStore } from '../stores/settings'

const props = withDefaults(
  defineProps<{
    size?: 'sm' | 'md' | 'lg'
    lightOnHero?: boolean
  }>(),
  {
    size: 'md',
    lightOnHero: false,
  },
)

const settings = useSettingsStore()

const textSizeClass = computed(() => {
  if (props.size === 'sm') return 'text-xl'
  if (props.size === 'lg') return 'text-3xl'
  return 'text-2xl'
})

const computedHeight = computed(() => {
  if (props.size === 'sm') return Math.max(22, settings.logoHeight - 6)
  if (props.size === 'lg') return settings.logoHeight + 8
  return settings.logoHeight
})

const secondaryClass = computed(() =>
  props.lightOnHero ? 'text-white' : 'text-text-primary',
)
</script>
