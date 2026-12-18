<!-- components/FilterSidebar.vue -->
<template>
  <aside class="bg-bg-card rounded-xl p-5 space-y-6 font-vazir min-w-[220px] w-full lg:w-64 shrink-0 border border-white/5">
    <h2 class="text-base font-bold text-text-primary">فیلتر نتایج</h2>

    <!-- Genre -->
    <div>
      <h3 class="text-sm font-semibold text-text-secondary mb-3">ژانر</h3>
      <div class="flex flex-wrap gap-2">
        <button
          v-for="g in genres"
          :key="g"
          type="button"
          :class="[
            'text-xs px-3 py-1.5 rounded-full border transition-colors',
            filters.genres.includes(g)
              ? 'bg-accent border-accent text-white'
              : 'border-white/10 text-text-secondary hover:border-accent hover:text-accent'
          ]"
          @click="toggleGenre(g)"
        >
          {{ g }}
        </button>
      </div>
    </div>

    <!-- Year range (نوار کشویی یکپارچه دوطرفه راست‌به‌چپ: شروع سمت راست، سال جاری سمت چپ) -->
    <div>
      <div class="flex items-center justify-between mb-3">
        <h3 class="text-sm font-semibold text-text-secondary">سال تولید</h3>
        <span class="text-xs font-inter font-semibold text-text-primary bg-bg-elevated px-2.5 py-0.5 rounded-md border border-white/10">
          {{ filters.yearFrom }} تا {{ filters.yearTo }}
        </span>
      </div>

      <div class="relative h-7 flex items-center select-none" dir="rtl">
        <!-- پس‌زمینه نوار -->
        <div class="w-full h-1.5 rounded-full bg-bg-elevated relative overflow-hidden">
          <!-- بازه انتخاب‌شده (در RTL از راست به چپ پر می‌شود) -->
          <div
            class="absolute top-0 bottom-0 bg-accent rounded-full"
            :style="{ right: `${fromPercent}%`, left: `${100 - toPercent}%` }"
          />
        </div>

        <!-- دستگیره سال شروع (سمت راست) -->
        <input
          type="range"
          dir="rtl"
          :min="MIN_YEAR"
          :max="MAX_YEAR"
          :value="filters.yearFrom"
          aria-label="از سال"
          class="dual-range"
          :style="{ zIndex: filters.yearFrom > MAX_YEAR - 10 ? 5 : 3 }"
          @input="onYearFromInput"
        />

        <!-- دستگیره سال پایان (سمت چپ - سال میلادی جاری) -->
        <input
          type="range"
          dir="rtl"
          :min="MIN_YEAR"
          :max="MAX_YEAR"
          :value="filters.yearTo"
          aria-label="تا سال"
          class="dual-range"
          style="z-index: 4"
          @input="onYearToInput"
        />
      </div>

      <!-- در RTL: اولین عنصر سمت راست (سال شروع) و دومین عنصر سمت چپ (سال جاری میلادی) -->
      <div class="flex justify-between text-[11px] font-inter text-text-muted mt-0.5" dir="rtl">
        <span>{{ MIN_YEAR }}</span>
        <span>{{ MAX_YEAR }}</span>
      </div>
    </div>

    <!-- IMDB score (نوار کشویی یکپارچه دوطرفه راست‌به‌چپ: 0 سمت راست و 10 سمت چپ) -->
    <div>
      <div class="flex items-center justify-between mb-3">
        <h3 class="text-sm font-semibold text-text-secondary">امتیاز IMDB</h3>
        <span class="text-xs font-inter font-semibold text-gold bg-bg-elevated px-2.5 py-0.5 rounded-md border border-white/10">
          {{ filters.minImdb }} تا {{ filters.maxImdb }}
        </span>
      </div>

      <div class="relative h-7 flex items-center select-none" dir="rtl">
        <!-- پس‌زمینه نوار -->
        <div class="w-full h-1.5 rounded-full bg-bg-elevated relative overflow-hidden">
          <!-- بازه انتخاب‌شده (در RTL از راست به چپ پر می‌شود) -->
          <div
            class="absolute top-0 bottom-0 bg-accent rounded-full"
            :style="{ right: `${imdbFromPercent}%`, left: `${100 - imdbToPercent}%` }"
          />
        </div>

        <!-- دستگیره حداقل امتیاز (سمت راست) -->
        <input
          type="range"
          dir="rtl"
          :min="MIN_IMDB"
          :max="MAX_IMDB"
          step="0.5"
          :value="filters.minImdb"
          aria-label="حداقل امتیاز IMDB"
          class="dual-range"
          :style="{ zIndex: filters.minImdb > MAX_IMDB - 1.5 ? 5 : 3 }"
          @input="onImdbFromInput"
        />

        <!-- دستگیره حداکثر امتیاز (سمت چپ) -->
        <input
          type="range"
          dir="rtl"
          :min="MIN_IMDB"
          :max="MAX_IMDB"
          step="0.5"
          :value="filters.maxImdb"
          aria-label="حداکثر امتیاز IMDB"
          class="dual-range"
          style="z-index: 4"
          @input="onImdbToInput"
        />
      </div>

      <div class="flex justify-between text-[11px] font-inter text-text-muted mt-0.5" dir="rtl">
        <span>{{ MIN_IMDB }}</span>
        <span>{{ MAX_IMDB }}</span>
      </div>
    </div>

    <!-- Type -->
    <div>
      <h3 class="text-sm font-semibold text-text-secondary mb-3">نوع</h3>
      <div class="flex gap-2">
        <button
          v-for="t in types"
          :key="t.value"
          type="button"
          :class="[
            'flex-1 text-xs py-2 rounded-lg border transition-colors',
            filters.type === t.value
              ? 'bg-accent border-accent text-white'
              : 'border-white/10 text-text-secondary hover:border-accent'
          ]"
          @click="filters.type = t.value as any; emitChange()"
        >
          {{ t.label }}
        </button>
      </div>
    </div>

    <!-- Language -->
    <div>
      <h3 class="text-sm font-semibold text-text-secondary mb-3">زبان</h3>
      <select
        v-model="filters.language"
        class="w-full bg-bg-elevated border border-white/10 rounded-lg px-3 py-2 text-sm text-text-primary focus:outline-none focus:border-accent"
        @change="emitChange"
      >
        <option value="">همه زبان‌ها</option>
        <option value="فارسی">فارسی</option>
        <option value="انگلیسی">انگلیسی</option>
      </select>
    </div>

    <!-- Reset -->
    <button
      type="button"
      class="w-full py-2 rounded-lg border border-white/10 text-text-secondary hover:border-accent hover:text-accent text-sm transition-colors"
      @click="resetFilters"
    >
      پاک کردن فیلترها
    </button>
  </aside>
</template>

<script setup lang="ts">
import { computed, reactive } from 'vue'

export interface Filters {
  genres: string[]
  yearFrom: number
  yearTo: number
  minImdb: number
  maxImdb: number
  type: 'all' | 'movie' | 'series'
  language: string
}

const MIN_YEAR = 1960
const MAX_YEAR = new Date().getFullYear()
const MIN_IMDB = 0
const MAX_IMDB = 10

const emit = defineEmits<{
  'filter-change': [filters: Filters]
}>()

const genres = ['درام', 'کمدی', 'اکشن', 'معمایی', 'عاشقانه', 'تاریخی', 'جنایی', 'علمی‌تخیلی', 'خانوادگی', 'ماجرایی', 'فانتزی', 'اجتماعی']
const types = [
  { value: 'all', label: 'همه' },
  { value: 'movie', label: 'فیلم' },
  { value: 'series', label: 'سریال' },
]

const filters = reactive<Filters>({
  genres: [],
  yearFrom: MIN_YEAR,
  yearTo: MAX_YEAR,
  minImdb: MIN_IMDB,
  maxImdb: MAX_IMDB,
  type: 'all',
  language: '',
})

const fromPercent = computed(() => ((filters.yearFrom - MIN_YEAR) / (MAX_YEAR - MIN_YEAR)) * 100)
const toPercent = computed(() => ((filters.yearTo - MIN_YEAR) / (MAX_YEAR - MIN_YEAR)) * 100)

function onYearFromInput(e: Event) {
  const val = Number((e.target as HTMLInputElement).value)
  filters.yearFrom = Math.min(val, filters.yearTo)
  emitChange()
}

function onYearToInput(e: Event) {
  const val = Number((e.target as HTMLInputElement).value)
  filters.yearTo = Math.max(val, filters.yearFrom)
  emitChange()
}

// محاسبه درصد بازه امتیاز IMDB برای نوار دوطرفه
const imdbFromPercent = computed(() => ((filters.minImdb - MIN_IMDB) / (MAX_IMDB - MIN_IMDB)) * 100)
const imdbToPercent = computed(() => ((filters.maxImdb - MIN_IMDB) / (MAX_IMDB - MIN_IMDB)) * 100)

function onImdbFromInput(e: Event) {
  const val = Number((e.target as HTMLInputElement).value)
  filters.minImdb = Math.min(val, filters.maxImdb)
  emitChange()
}

function onImdbToInput(e: Event) {
  const val = Number((e.target as HTMLInputElement).value)
  filters.maxImdb = Math.max(val, filters.minImdb)
  emitChange()
}

function toggleGenre(g: string) {
  const idx = filters.genres.indexOf(g)
  if (idx === -1) filters.genres.push(g)
  else filters.genres.splice(idx, 1)
  emitChange()
}

function emitChange() {
  emit('filter-change', { ...filters, genres: [...filters.genres] })
}

function resetFilters() {
  filters.genres = []
  filters.yearFrom = MIN_YEAR
  filters.yearTo = MAX_YEAR
  filters.minImdb = MIN_IMDB
  filters.maxImdb = MAX_IMDB
  filters.type = 'all'
  filters.language = ''
  emitChange()
}
</script>

<style scoped>
.dual-range {
  position: absolute;
  inset: 0;
  width: 100%;
  margin: 0;
  background: transparent;
  pointer-events: none;
  appearance: none;
  -webkit-appearance: none;
}

.dual-range::-webkit-slider-runnable-track {
  background: transparent;
  height: 6px;
}

.dual-range::-webkit-slider-thumb {
  pointer-events: auto;
  appearance: none;
  -webkit-appearance: none;
  width: 18px;
  height: 18px;
  margin-top: -6px;
  border-radius: 9999px;
  background: #e50914;
  border: 2.5px solid #ffffff;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.35);
  cursor: pointer;
  transition: transform 0.15s ease;
}

.dual-range::-webkit-slider-thumb:hover,
.dual-range::-webkit-slider-thumb:active {
  transform: scale(1.15);
}

.dual-range::-moz-range-track {
  background: transparent;
  height: 6px;
}

.dual-range::-moz-range-thumb {
  pointer-events: auto;
  width: 18px;
  height: 18px;
  border-radius: 9999px;
  background: #e50914;
  border: 2.5px solid #ffffff;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.35);
  cursor: pointer;
  transition: transform 0.15s ease;
}

.dual-range::-moz-range-thumb:hover,
.dual-range::-moz-range-thumb:active {
  transform: scale(1.15);
}
</style>
