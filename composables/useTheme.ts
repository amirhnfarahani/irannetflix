// iranflix/composables/useTheme.ts — مدیریت دارک مود و لایت مود
import { useState } from '#app'

export type ThemeMode = 'dark' | 'light'

const THEME_KEY = 'iranflix_theme_v1'

export const useTheme = () => {
  const theme = useState<ThemeMode>('iranflix_theme', () => 'dark')

  function applyTheme(mode: ThemeMode) {
    theme.value = mode
    if (!import.meta.client) return
    const html = document.documentElement
    if (mode === 'light') {
      html.classList.add('light')
      html.classList.remove('dark')
    } else {
      html.classList.add('dark')
      html.classList.remove('light')
    }
    localStorage.setItem(THEME_KEY, mode)
  }

  function initTheme() {
    if (!import.meta.client) return
    const saved = localStorage.getItem(THEME_KEY) as ThemeMode | null
    if (saved === 'light' || saved === 'dark') {
      applyTheme(saved)
    } else {
      applyTheme('dark')
    }
  }

  function toggleTheme() {
    applyTheme(theme.value === 'dark' ? 'light' : 'dark')
  }

  return {
    theme,
    initTheme,
    toggleTheme,
    applyTheme,
  }
}
