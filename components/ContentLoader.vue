<!-- components/ContentLoader.vue — کانتنت لودر SVG حرفه‌ای با موج درخشان مورب -->
<template>
  <svg
    :viewBox="`0 0 ${width} ${height}`"
    :preserveAspectRatio="preserveAspectRatio"
    class="w-full h-full block"
    role="img"
    aria-label="در حال بارگذاری..."
  >
    <rect
      x="0"
      y="0"
      :width="width"
      :height="height"
      :clip-path="`url(#${clipId})`"
      :style="{ fill: `url(#${gradId})` }"
    />
    <defs>
      <clipPath :id="clipId">
        <slot />
      </clipPath>

      <linearGradient
        :id="gradId"
        x1="0%"
        y1="0%"
        x2="100%"
        y2="0%"
        gradientTransform="rotate(-14)"
      >
        <stop offset="0%" :stop-color="baseColor" stop-opacity="1">
          <animate
            attributeName="offset"
            values="-2; -2; 1"
            keyTimes="0; 0.2; 1"
            :dur="`${speed}s`"
            :begin="`${delay}s`"
            repeatCount="indefinite"
          />
        </stop>
        <stop offset="35%" :stop-color="baseColor" stop-opacity="1">
          <animate
            attributeName="offset"
            values="-1.3; -1.3; 1.7"
            keyTimes="0; 0.2; 1"
            :dur="`${speed}s`"
            :begin="`${delay}s`"
            repeatCount="indefinite"
          />
        </stop>
        <stop offset="50%" :stop-color="highlightColor" stop-opacity="1">
          <animate
            attributeName="offset"
            values="-1; -1; 2"
            keyTimes="0; 0.2; 1"
            :dur="`${speed}s`"
            :begin="`${delay}s`"
            repeatCount="indefinite"
          />
        </stop>
        <stop offset="65%" :stop-color="baseColor" stop-opacity="1">
          <animate
            attributeName="offset"
            values="-0.7; -0.7; 2.3"
            keyTimes="0; 0.2; 1"
            :dur="`${speed}s`"
            :begin="`${delay}s`"
            repeatCount="indefinite"
          />
        </stop>
        <stop offset="100%" :stop-color="baseColor" stop-opacity="1">
          <animate
            attributeName="offset"
            values="0; 0; 3"
            keyTimes="0; 0.2; 1"
            :dur="`${speed}s`"
            :begin="`${delay}s`"
            repeatCount="indefinite"
          />
        </stop>
      </linearGradient>
    </defs>
  </svg>
</template>

<script setup lang="ts">
import { computed, useId } from 'vue'
import { useTheme } from '../composables/useTheme'

withDefaults(
  defineProps<{
    width?: number
    height?: number
    speed?: number
    delay?: number
    preserveAspectRatio?: string
  }>(),
  {
    width: 400,
    height: 200,
    speed: 1.5,
    delay: 0,
    preserveAspectRatio: 'none',
  },
)

const uid = useId()
const clipId = `vcl-clip-${uid}`
const gradId = `vcl-grad-${uid}`

const { theme } = useTheme()
const baseColor = computed(() => (theme.value === 'light' ? '#e2e6ec' : '#18181b'))
const highlightColor = computed(() => (theme.value === 'light' ? '#f8fafc' : '#2f2f36'))
</script>
