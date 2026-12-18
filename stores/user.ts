// iranflix/stores/user.ts — مدیریت احراز هویت JWT، پنل کاربری و مدیریت کاربران (متصل به ASP.NET Core API)
import { defineStore } from 'pinia'
import { navigateTo } from '#app'
import { makeAvatar, AVATAR_COLORS } from '~/utils/avatar'
import { useApi, getAuthToken, setAuthToken } from '../composables/useApi'

export type Plan = 'free' | 'premium'
export type Role = 'user' | 'admin'

export interface HistoryItem {
  id: number
  watchedAt: string
  progress: number // درصد 0 تا 100
}

export interface DownloadItem {
  id: number
  quality: string
  at: string
}

export interface UserRecord {
  id: number
  name: string
  email: string
  avatar: string
  plan: Plan
  role: Role
  status: 'active' | 'banned'
  createdAt: string
  lastLogin?: string
  watchlist: number[]
  watchHistory: HistoryItem[]
  downloads: DownloadItem[]
}

export interface Result {
  ok: boolean
  error?: string
}

let restorePromise: Promise<void> | null = null
const emailOk = (e: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(e)

function normalizeUser(raw: any): UserRecord {
  const id = Number(raw.id) || 0
  const name = String(raw.name || 'کاربر')
  return {
    id,
    name,
    email: String(raw.email || ''),
    avatar: raw.avatar ? String(raw.avatar) : makeAvatar(name, AVATAR_COLORS[id % AVATAR_COLORS.length]),
    plan: raw.plan === 'premium' ? 'premium' : 'free',
    role: raw.role === 'admin' ? 'admin' : 'user',
    status: raw.status === 'banned' ? 'banned' : 'active',
    createdAt: raw.createdAt || new Date().toISOString(),
    lastLogin: raw.lastLogin ?? undefined,
    watchlist: Array.isArray(raw.watchlist) ? raw.watchlist : [],
    watchHistory: Array.isArray(raw.watchHistory) ? raw.watchHistory : [],
    downloads: Array.isArray(raw.downloads) ? raw.downloads : [],
  }
}

interface UserState {
  users: UserRecord[]
  currentUserId: number | null
  ready: boolean
}

export const useUserStore = defineStore('user', {
  state: (): UserState => ({
    users: [],
    currentUserId: null,
    ready: false,
  }),

  getters: {
    currentUser: (s): UserRecord | null => {
      const u = s.users.find((x) => x.id === s.currentUserId)
      return u && u.status === 'active' ? u : null
    },
    isLoggedIn(): boolean {
      return !!this.currentUser
    },
    isAdmin(): boolean {
      return this.currentUser?.role === 'admin'
    },
    profile(): { id: number; name: string; email: string; avatar: string; plan: Plan; role: Role } | null {
      const u = this.currentUser
      return u ? { id: u.id, name: u.name, email: u.email, avatar: u.avatar, plan: u.plan, role: u.role } : null
    },
    watchlist(): number[] {
      return this.currentUser?.watchlist ?? []
    },
    watchHistory(): HistoryItem[] {
      return this.currentUser?.watchHistory ?? []
    },
    downloads(): DownloadItem[] {
      return this.currentUser?.downloads ?? []
    },
    isInWatchlist(): (id: number) => boolean {
      return (id: number) => this.watchlist.includes(id)
    },
  },

  actions: {
    // ───────── همگام‌سازی نشست کاربر با توکن JWT ─────────
    _upsertUser(raw: any): UserRecord {
      const user = normalizeUser(raw)
      const idx = this.users.findIndex((u) => u.id === user.id)
      if (idx === -1) this.users.unshift(user)
      else this.users[idx] = user
      return user
    },

    async restoreSession() {
      if (!import.meta.client || this.ready) return
      if (restorePromise) return restorePromise

      restorePromise = (async () => {
        const api = useApi()
        const token = getAuthToken()
        if (token) {
          try {
            const raw = await api.get<any>('/auth/me')
            const u = this._upsertUser(raw)
            this.currentUserId = u.id
          } catch {
            setAuthToken(null)
            this.currentUserId = null
          }
        }
        this.ready = true
      })()

      try {
        await restorePromise
      } finally {
        restorePromise = null
      }
    },

    // ───────── احراز هویت ─────────
    async login(email: string, password: string): Promise<Result> {
      const api = useApi()
      try {
        const res = await api.post<{ token: string; user: any }>('/auth/login', {
          email: email.trim(),
          password,
        })
        setAuthToken(res.token)
        const u = this._upsertUser(res.user)
        this.currentUserId = u.id
        this.ready = true
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'ایمیل یا رمز عبور اشتباه است.' }
      }
    },

    async register(data: { name: string; email: string; password: string; plan?: Plan }): Promise<Result> {
      const name = data.name.trim()
      const email = data.email.trim().toLowerCase()
      if (!name) return { ok: false, error: 'نام را وارد کنید.' }
      if (!emailOk(email)) return { ok: false, error: 'ایمیل معتبر نیست.' }
      if (data.password.length < 8) return { ok: false, error: 'رمز عبور باید حداقل ۸ کاراکتر باشد.' }

      const api = useApi()
      try {
        const avatar = makeAvatar(name, AVATAR_COLORS[Math.floor(Math.random() * AVATAR_COLORS.length)])
        const res = await api.post<{ token: string; user: any }>('/auth/register', {
          name,
          email,
          password: data.password,
          plan: data.plan ?? 'free',
          avatar,
        })
        setAuthToken(res.token)
        const u = this._upsertUser(res.user)
        this.currentUserId = u.id
        this.ready = true
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'ثبت‌نام ناموفق بود.' }
      }
    },

    logout() {
      setAuthToken(null)
      this.currentUserId = null
    },

    // ───────── لیست من / تاریخچه / دانلود ─────────
    toggleWatchlist(id: number): boolean {
      const u = this.currentUser
      if (!u) {
        if (import.meta.client) navigateTo('/login')
        return false
      }
      const idx = u.watchlist.indexOf(id)
      if (idx === -1) u.watchlist.push(id)
      else u.watchlist.splice(idx, 1)

      const api = useApi()
      api.post(`/panel/watchlist/${id}`).catch(() => {})
      return idx === -1
    },

    addToHistory(id: number, progress = 10) {
      const u = this.currentUser
      if (!u) return
      const p = Math.min(100, Math.max(0, Math.round(progress)))
      const prev = u.watchHistory.find((h) => h.id === id)
      u.watchHistory = [
        { id, watchedAt: new Date().toISOString(), progress: prev ? Math.max(prev.progress, p) : p },
        ...u.watchHistory.filter((h) => h.id !== id),
      ].slice(0, 50)

      const api = useApi()
      api.post(`/panel/history/${id}?progress=${p}`).catch(() => {})
    },

    removeFromHistory(id: number) {
      const u = this.currentUser
      if (!u) return
      u.watchHistory = u.watchHistory.filter((h) => h.id !== id)

      const api = useApi()
      api.del(`/panel/history/${id}`).catch(() => {})
    },

    clearHistory() {
      const u = this.currentUser
      if (!u) return
      u.watchHistory = []

      const api = useApi()
      api.del('/panel/history').catch(() => {})
    },

    addDownload(id: number, quality = '720p') {
      this.recordDownload(id, quality)
    },

    recordDownload(id: number, quality = '720p') {
      const u = this.currentUser
      if (!u) return
      u.downloads = [
        { id, quality, at: new Date().toISOString() },
        ...u.downloads.filter((d) => !(d.id === id && d.quality === quality)),
      ].slice(0, 50)

      const api = useApi()
      api.post(`/panel/downloads/${id}?quality=${encodeURIComponent(quality)}`).catch(() => {})
    },

    clearDownloads() {
      const u = this.currentUser
      if (!u) return
      u.downloads = []

      const api = useApi()
      api.del('/panel/downloads').catch(() => {})
    },

    // ───────── پروفایل و اشتراک ─────────
    async updateProfile(patch: { name?: string; email?: string; avatar?: string }): Promise<Result> {
      const u = this.currentUser
      if (!u) return { ok: false, error: 'ابتدا وارد شوید.' }

      const api = useApi()
      try {
        const updated = await api.put<any>('/panel/profile', patch)
        this._upsertUser(updated)
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'خطا در ذخیره پروفایل.' }
      }
    },

    async changePassword(oldPass: string, newPass: string): Promise<Result> {
      const u = this.currentUser
      if (!u) return { ok: false, error: 'ابتدا وارد شوید.' }
      if (newPass.length < 8) return { ok: false, error: 'رمز جدید باید حداقل ۸ کاراکتر باشد.' }

      const api = useApi()
      try {
        await api.put('/panel/password', { oldPassword: oldPass, newPassword: newPass })
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'خطا در تغییر رمز.' }
      }
    },

    async setPlan(plan: Plan) {
      const u = this.currentUser
      if (!u) return

      const api = useApi()
      try {
        await api.post('/panel/subscription', { plan })
        u.plan = plan
      } catch {
        /* ignore */
      }
    },

    // ───────── مدیریت (فقط ادمین) ─────────
    async loadAllUsers() {
      const api = useApi()
      if (!this.isAdmin) return
      try {
        const list = await api.get<any[]>('/admin/users')
        if (Array.isArray(list)) {
          this.users = list.map(normalizeUser)
        }
      } catch {
        /* ignore */
      }
    },

    async adminUpdateUser(id: number, patch: Partial<Pick<UserRecord, 'role' | 'plan' | 'status' | 'name'>>): Promise<Result> {
      if (!this.isAdmin) return { ok: false, error: 'دسترسی ندارید.' }

      const api = useApi()
      try {
        const updated = await api.put<any>(`/admin/users/${id}`, patch)
        this._upsertUser(updated)
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'خطا در ویرایش کاربر.' }
      }
    },

    async adminDeleteUser(id: number): Promise<Result> {
      if (!this.isAdmin) return { ok: false, error: 'دسترسی ندارید.' }

      const api = useApi()
      try {
        await api.del(`/admin/users/${id}`)
        this.users = this.users.filter((x) => x.id !== id)
        return { ok: true }
      } catch (err: any) {
        return { ok: false, error: err?.message ?? 'خطا در حذف کاربر.' }
      }
    },
  },
})
