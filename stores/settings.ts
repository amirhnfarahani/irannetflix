// stores/settings.ts — تنظیمات برند و لوگوی سایت (قابل تغییر توسط ادمین)
import { defineStore } from 'pinia'
import { useApi } from '../composables/useApi'

export interface SiteSettings {
  logoUrl: string
  logoPrimaryText: string
  logoSecondaryText: string
  logoHeight: number
}

const SETTINGS_KEY = 'irannetflix_settings_v1'

const DEFAULT_SETTINGS: SiteSettings = {
  logoUrl: '',
  logoPrimaryText: 'IRAN',
  logoSecondaryText: 'NETFLIX',
  logoHeight: 34,
}

export const useSettingsStore = defineStore('settings', {
  state: (): SiteSettings & { loaded: boolean } => ({
    ...DEFAULT_SETTINGS,
    loaded: false,
  }),

  actions: {
    async loadSettings() {
      if (this.loaded) return
      const api = useApi()
      if (api.useBackend) {
        try {
          const res = await api.get<Partial<SiteSettings>>('/settings')
          Object.assign(this, DEFAULT_SETTINGS, res)
          this.loaded = true
          return
        } catch {
          /* fallback to local */
        }
      }

      if (import.meta.client) {
        try {
          const raw = localStorage.getItem(SETTINGS_KEY)
          if (raw) {
            const parsed = JSON.parse(raw)
            Object.assign(this, DEFAULT_SETTINGS, parsed)
          }
        } catch {
          /* ignore */
        }
        this.loaded = true
      }
    },

    async saveSettings(patch: Partial<SiteSettings>) {
      const next: SiteSettings = {
        logoUrl: patch.logoUrl !== undefined ? patch.logoUrl : this.logoUrl,
        logoPrimaryText: (patch.logoPrimaryText ?? this.logoPrimaryText).trim() || 'IRAN',
        logoSecondaryText: (patch.logoSecondaryText ?? this.logoSecondaryText).trim() || 'NETFLIX',
        logoHeight: Math.min(60, Math.max(22, Number(patch.logoHeight ?? this.logoHeight) || 34)),
      }

      const api = useApi()
      if (api.useBackend) {
        await api.put('/settings', next)
      }

      Object.assign(this, next)
      if (import.meta.client) {
        localStorage.setItem(SETTINGS_KEY, JSON.stringify(next))
      }
    },

    async resetLogo() {
      await this.saveSettings({ ...DEFAULT_SETTINGS })
    },
  },
})
