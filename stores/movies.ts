// iranflix/stores/movies.ts
import { defineStore } from 'pinia'
import { useApi } from '../composables/useApi'

export interface DownloadLinkItem {
  quality: string // '360' | '480' | '720' | '1080' | '2160'
  url: string
  sizeMB?: number
  label?: string // مثلا: دوبله فارسی یا زیرنویس چسبیده
}

export interface SubtitleItem {
  label: string // مثلا: فارسی
  srclang: string // مثلا: fa
  src: string // آدرس فایل .vtt
  default?: boolean
}

export interface EpisodeItem {
  number: number
  title: string
  duration?: number
  synopsis?: string
  video_url?: string
  download_links?: DownloadLinkItem[]
}

export interface SeasonItem {
  seasonNumber: number
  title?: string
  episodes: EpisodeItem[]
}

export interface AdminReply {
  adminName: string
  text: string
  date: string
}

export interface MovieComment {
  id: number
  movieId: number
  userId?: number
  user: string
  avatar?: string
  rating: number
  date: string
  editedAt?: string
  text: string
  adminReply?: AdminReply
}

export interface Movie {
  id: number
  title_fa: string
  title_en: string
  year: number
  duration: number
  imdb: number
  poster: string
  backdrop: string
  genre: string[]
  director: string
  cast: string[]
  synopsis_fa: string
  category: string[]
  trailer_url: string
  video_url?: string
  download_links?: DownloadLinkItem[]
  subtitles?: SubtitleItem[]
  type: 'movie' | 'series'
  seasons?: number
  episodes?: number
  season_list?: SeasonItem[]
  country: string
  language: string
}

export interface MovieOverrides {
  added: Movie[]
  edited: Record<number, Movie>
  deleted: number[]
}

const OVERRIDES_KEY = 'iranflix_movies_overrides_v1'
const COMMENTS_KEY = 'iranflix_movie_comments_v1'
const DEFAULT_REPLIES_KEY = 'iranflix_default_replies_v1'
let baseCache: Movie[] = []

const DEFAULT_COMMENTS: MovieComment[] = [
  {
    id: 101,
    movieId: 0,
    user: 'رضا محمدی',
    rating: 9,
    date: '۱۲ آذر ۱۴۰۳',
    text: 'یکی از بهترین فیلم‌هایی بود که دیدم. داستان عمیق و بازی‌های درخشان. واقعاً توصیه می‌کنم.',
  },
  {
    id: 102,
    movieId: 0,
    user: 'مریم احمدی',
    rating: 8,
    date: '۵ آبان ۱۴۰۳',
    text: 'فیلم خوبی بود ولی انتظار داشتم کمی بیشتر به جزئیات پرداخته شود. در کل ارزش دیدن دارد.',
  },
  {
    id: 103,
    movieId: 0,
    user: 'حسین کریمی',
    rating: 10,
    date: '۲ مهر ۱۴۰۳',
    text: 'شاهکار مطلق! این فیلم یکی از بهترین تجربیات سینمایی زندگیم بود. همه باید ببینند.',
  },
]

async function getBase(): Promise<Movie[]> {
  if (baseCache.length === 0) {
    const { default: data } = await import('../data/movies.json')
    baseCache = data as Movie[]
  }
  return baseCache
}

interface MoviesState {
  overrides: MovieOverrides
  clientReady: boolean
  all: Movie[]
  featured: Movie | null
  rows: Record<string, Movie[]>
  currentMovie: Movie | null
  commentsByMovie: Record<number, MovieComment[]>
  defaultReplies: Record<string, AdminReply>
  searchResults: Movie[]
  loading: boolean
  error: string | null
  searchQuery: string
}

export const useMoviesStore = defineStore('movies', {
  state: (): MoviesState => ({
    overrides: { added: [], edited: {}, deleted: [] },
    clientReady: false,
    all: [],
    featured: null,
    rows: {},
    currentMovie: null,
    commentsByMovie: {},
    defaultReplies: {},
    searchResults: [],
    loading: false,
    error: null,
    searchQuery: '',
  }),

  getters: {
    getMovieById: (state) => (id: number) => state.all.find(m => m.id === id),
    moviesByCategory: (state) => (category: string) =>
      state.all.filter(m => m.category.includes(category)),
    onlyMovies: (state) => state.all.filter(m => m.type === 'movie'),
    onlySeries: (state) => state.all.filter(m => m.type === 'series'),
    getCommentsByMovieId: (state) => (movieId: number): MovieComment[] => {
      const custom = state.commentsByMovie[movieId] ?? []
      const defaults = DEFAULT_COMMENTS.map((c) => ({
        ...c,
        movieId,
        adminReply: state.defaultReplies[`${movieId}-${c.id}`],
      }))
      return [...custom, ...defaults]
    },
    allUserComments: (state): MovieComment[] => {
      const list: MovieComment[] = []
      for (const [mId, items] of Object.entries(state.commentsByMovie)) {
        for (const c of items) {
          list.push({ ...c, movieId: c.movieId || Number(mId) })
        }
      }
      // نظرات پیش‌فرض که مدیر در صفحه فیلم به آن‌ها پاسخ داده هم در پنل مدیریت نمایش داده شوند
      for (const [key, reply] of Object.entries(state.defaultReplies)) {
        const [mIdStr, cIdStr] = key.split('-')
        const mId = Number(mIdStr)
        const cId = Number(cIdStr)
        const base = DEFAULT_COMMENTS.find((c) => c.id === cId)
        if (base && !list.some((x) => x.movieId === mId && x.id === cId)) {
          list.push({ ...base, movieId: mId, adminReply: reply })
        }
      }
      return list.sort((a, b) => b.id - a.id)
    },
    getCommentsByUser: (state) => (userId?: number, userName?: string): MovieComment[] => {
      const allUserComments: MovieComment[] = []
      for (const [mId, list] of Object.entries(state.commentsByMovie)) {
        for (const c of list) {
          const matchById = userId != null && c.userId === userId
          const matchByName = c.userId == null && !!userName && c.user === userName
          if (matchById || matchByName) {
            allUserComments.push({ ...c, movieId: c.movieId || Number(mId) })
          }
        }
      }
      return allUserComments.sort((a, b) => b.id - a.id)
    },
    hasOverrides: (state) =>
      state.overrides.added.length > 0 ||
      state.overrides.deleted.length > 0 ||
      Object.keys(state.overrides.edited).length > 0,
  },

  actions: {
    async loadAll(force = false) {
      if (this.all.length > 0 && !force) return

      this.loading = true
      this.error = null
      const api = useApi()

      try {
        if (api.useBackend) {
          const res = await api.get<{ movies?: Movie[] } | Movie[]>('/movies', { page: 1, pageSize: 100 })
          this.all = Array.isArray(res) ? res : (res.movies ?? [])
          this._buildState()
          if (import.meta.client) this.clientReady = true
          return
        }

        // حالت محلی / دمو: دیتا مستقیم import می‌شود
        await getBase()
        this._readOverrides()
        this._compose()
        if (import.meta.client) this.clientReady = true
      } catch (e: any) {
        console.error('Failed to load movies:', e)
        this.error = e?.message || 'خطا در دریافت لیست فیلم‌ها'
        // فال‌بک به دیتای محلی در صورت قطعی سرور
        if (this.all.length === 0) {
          await getBase()
          this._readOverrides()
          this._compose()
        }
      } finally {
        this.loading = false
      }
    },

    async initClient() {
      if (!import.meta.client || this.clientReady) return
      const api = useApi()
      this._readComments()
      if (api.useBackend) {
        this.clientReady = true
        return
      }
      await getBase()
      this._readOverrides()
      this._compose()
      this.clientReady = true
    },

    async ensureReady() {
      await this.loadAll()
      await this.initClient()
    },

    _readOverrides() {
      if (!import.meta.client) return
      try {
        const raw = localStorage.getItem(OVERRIDES_KEY)
        if (raw) {
          const parsed = JSON.parse(raw)
          this.overrides = {
            added: parsed.added ?? [],
            edited: parsed.edited ?? {},
            deleted: parsed.deleted ?? [],
          }
        }
      } catch {
        /* ignore */
      }
    },

    _saveOverrides() {
      if (!import.meta.client) return
      localStorage.setItem(OVERRIDES_KEY, JSON.stringify(this.overrides))
    },

    _readComments() {
      if (!import.meta.client) return
      try {
        const raw = localStorage.getItem(COMMENTS_KEY)
        if (raw) this.commentsByMovie = JSON.parse(raw)
        const rawDef = localStorage.getItem(DEFAULT_REPLIES_KEY)
        if (rawDef) this.defaultReplies = JSON.parse(rawDef)
      } catch {
        /* ignore */
      }
    },

    _saveComments() {
      if (!import.meta.client) return
      localStorage.setItem(COMMENTS_KEY, JSON.stringify(this.commentsByMovie))
      localStorage.setItem(DEFAULT_REPLIES_KEY, JSON.stringify(this.defaultReplies))
    },

    _compose() {
      const { added, edited, deleted } = this.overrides
      this.all = baseCache
        .filter((m) => !deleted.includes(m.id))
        .map((m) => edited[m.id] ?? m)
        .concat(added)
      this._buildState()
    },

    // ───────── نظرات کاربران (آماده اتصال به API) ─────────
    async loadComments(movieId: number) {
      const api = useApi()
      if (api.useBackend) {
        try {
          const list = await api.get<MovieComment[]>(`/movies/${movieId}/comments`)
          this.commentsByMovie[movieId] = list
          return
        } catch (e) {
          console.error('Failed to load comments from API:', e)
        }
      }
      this._readComments()
    },

    async loadUserComments() {
      const api = useApi()
      if (api.useBackend) {
        try {
          const list = await api.get<MovieComment[]>('/comments/me')
          const grouped: Record<number, MovieComment[]> = { ...this.commentsByMovie }
          for (const c of list) {
            if (!grouped[c.movieId]) grouped[c.movieId] = []
            if (!grouped[c.movieId].some((x) => x.id === c.id)) {
              grouped[c.movieId].push(c)
            }
          }
          this.commentsByMovie = grouped
          return
        } catch (e) {
          console.error('Failed to load user comments from API:', e)
        }
      }
      this._readComments()
    },

    async addComment(
      movieId: number,
      payload: { userId?: number; user: string; avatar?: string; rating: number; text: string },
    ): Promise<MovieComment> {
      const api = useApi()
      if (api.useBackend) {
        const created = await api.post<MovieComment>(`/movies/${movieId}/comments`, payload)
        if (!this.commentsByMovie[movieId]) this.commentsByMovie[movieId] = []
        this.commentsByMovie[movieId].unshift(created)
        return created
      }

      this._readComments()
      const dateFa = new Intl.DateTimeFormat('fa-IR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      }).format(new Date())

      const newComment: MovieComment = {
        id: Date.now(),
        movieId,
        userId: payload.userId,
        user: payload.user,
        avatar: payload.avatar,
        rating: payload.rating,
        date: dateFa,
        text: payload.text.trim(),
      }
      if (!this.commentsByMovie[movieId]) this.commentsByMovie[movieId] = []
      this.commentsByMovie[movieId].unshift(newComment)
      this._saveComments()
      return newComment
    },

    async updateComment(
      movieId: number,
      commentId: number,
      payload: { rating: number; text: string },
    ): Promise<MovieComment | null> {
      const api = useApi()
      if (api.useBackend) {
        const updated = await api.put<MovieComment>(`/movies/${movieId}/comments/${commentId}`, payload)
        const list = this.commentsByMovie[movieId] ?? []
        const idx = list.findIndex((c) => c.id === commentId)
        if (idx !== -1) list[idx] = updated
        return updated
      }

      this._readComments()
      const list = this.commentsByMovie[movieId]
      if (!list) return null
      const idx = list.findIndex((c) => c.id === commentId)
      if (idx === -1) return null

      const editedFa = new Intl.DateTimeFormat('fa-IR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      }).format(new Date())

      const updated: MovieComment = {
        ...list[idx],
        rating: payload.rating,
        text: payload.text.trim(),
        editedAt: editedFa,
      }
      list[idx] = updated
      this._saveComments()
      return updated
    },

    async deleteComment(movieId: number, commentId: number): Promise<void> {
      const api = useApi()
      if (api.useBackend) {
        await api.del(`/movies/${movieId}/comments/${commentId}`)
        if (this.commentsByMovie[movieId]) {
          this.commentsByMovie[movieId] = this.commentsByMovie[movieId].filter((c) => c.id !== commentId)
        }
        return
      }

      this._readComments()
      if (this.commentsByMovie[movieId]) {
        this.commentsByMovie[movieId] = this.commentsByMovie[movieId].filter((c) => c.id !== commentId)
        this._saveComments()
      }
    },

    async replyToComment(
      movieId: number,
      commentId: number,
      payload: { adminName: string; text: string },
    ): Promise<AdminReply> {
      const api = useApi()
      if (api.useBackend) {
        const saved = await api.post<AdminReply>(`/movies/${movieId}/comments/${commentId}/reply`, payload)
        const list = this.commentsByMovie[movieId] ?? []
        const target = list.find((c) => c.id === commentId)
        if (target) target.adminReply = saved
        return saved
      }

      this._readComments()
      const dateFa = new Intl.DateTimeFormat('fa-IR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      }).format(new Date())

      const reply: AdminReply = {
        adminName: payload.adminName || 'مدیر سایت',
        text: payload.text.trim(),
        date: dateFa,
      }

      const list = this.commentsByMovie[movieId] ?? []
      const idx = list.findIndex((c) => c.id === commentId)
      if (idx !== -1) {
        const nextList = [...list]
        nextList[idx] = { ...nextList[idx], adminReply: reply }
        this.commentsByMovie = { ...this.commentsByMovie, [movieId]: nextList }
      } else {
        this.defaultReplies = { ...this.defaultReplies, [`${movieId}-${commentId}`]: reply }
      }
      this._saveComments()
      return reply
    },

    async deleteAdminReply(movieId: number, commentId: number): Promise<void> {
      const api = useApi()
      if (api.useBackend) {
        await api.del(`/movies/${movieId}/comments/${commentId}/reply`)
      } else {
        this._readComments()
      }
      const list = this.commentsByMovie[movieId] ?? []
      const idx = list.findIndex((c) => c.id === commentId)
      if (idx !== -1) {
        const nextList = [...list]
        const { adminReply: _removed, ...rest } = nextList[idx]
        nextList[idx] = rest
        this.commentsByMovie = { ...this.commentsByMovie, [movieId]: nextList }
      } else {
        const nextDef = { ...this.defaultReplies }
        delete nextDef[`${movieId}-${commentId}`]
        this.defaultReplies = nextDef
      }
      if (!api.useBackend) this._saveComments()
    },

    // ───────── مدیریت (پنل ادمین) ─────────
    async addMovie(data: Omit<Movie, 'id'>): Promise<Movie> {
      const api = useApi()
      if (api.useBackend) {
        const created = await api.post<Movie>('/movies', data)
        this.all.unshift(created)
        this._buildState()
        return created
      }

      const id = Math.max(0, ...baseCache.map((m) => m.id), ...this.overrides.added.map((m) => m.id)) + 1
      const movie: Movie = { ...data, id }
      this.overrides.added.push(movie)
      this._saveOverrides()
      this._compose()
      return movie
    },

    async updateMovie(movie: Movie): Promise<void> {
      const api = useApi()
      if (api.useBackend) {
        const updated = await api.put<Movie>(`/movies/${movie.id}`, movie)
        const idx = this.all.findIndex((m) => m.id === movie.id)
        if (idx !== -1) this.all[idx] = updated ?? movie
        this._buildState()
        return
      }

      const i = this.overrides.added.findIndex((m) => m.id === movie.id)
      if (i !== -1) this.overrides.added[i] = movie
      else this.overrides.edited[movie.id] = movie
      this._saveOverrides()
      this._compose()
    },

    async deleteMovie(id: number): Promise<void> {
      const api = useApi()
      if (api.useBackend) {
        await api.del(`/movies/${id}`)
        this.all = this.all.filter((m) => m.id !== id)
        this._buildState()
        return
      }

      const i = this.overrides.added.findIndex((m) => m.id === id)
      if (i !== -1) this.overrides.added.splice(i, 1)
      else {
        delete this.overrides.edited[id]
        if (!this.overrides.deleted.includes(id)) this.overrides.deleted.push(id)
      }
      this._saveOverrides()
      this._compose()
    },

    resetOverrides() {
      this.overrides = { added: [], edited: {}, deleted: [] }
      this._saveOverrides()
      this._compose()
    },

    _buildState() {
      const featuredCandidates = this.all.filter(m => m.category.includes('featured'))
      this.featured = featuredCandidates[0] ?? this.all[0] ?? null

      const categories: Record<string, string> = {
        cinema_now: 'در حال پخش در سینماها',
        popular_series: 'سریال‌های پرطرفدار',
        iranian_top: 'فیلم‌های ایرانی برتر',
        suggested: 'پیشنهاد ما برای شما',
        new: 'جدیدترین‌ها',
      }

      for (const [key] of Object.entries(categories)) {
        this.rows[key] = this.all.filter(m => m.category.includes(key))
      }
    },

    async fetchById(id: number) {
      const api = useApi()
      if (api.useBackend) {
        try {
          this.currentMovie = await api.get<Movie>(`/movies/${id}`)
          return
        } catch {
          /* fallback below */
        }
      }
      this.currentMovie = this.all.find(m => m.id === id) ?? null
    },

    async search(query: string) {
      this.searchQuery = query
      if (!query.trim()) {
        this.searchResults = []
        return
      }

      const api = useApi()
      if (api.useBackend) {
        this.loading = true
        try {
          const res = await api.get<{ movies?: Movie[] } | Movie[]>('/movies', { search: query.trim(), page: 1, pageSize: 50 })
          this.searchResults = Array.isArray(res) ? res : (res.movies ?? [])
          return
        } catch (e) {
          console.error('Search API failed, using local fallback:', e)
        } finally {
          this.loading = false
        }
      }

      const q = query.toLowerCase()
      this.searchResults = this.all.filter(m =>
        m.title_fa.includes(q) ||
        m.title_en.toLowerCase().includes(q) ||
        m.director.includes(q) ||
        m.genre.some(g => g.includes(q)) ||
        m.cast.some(c => c.includes(q))
      )
    },
  },
})
