// iranflix/stores/movies.ts — مدیریت فیلم‌ها، سریال‌ها و نظرات متصل به ASP.NET Core API و SQL Server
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

interface MoviesState {
  clientReady: boolean
  all: Movie[]
  featured: Movie | null
  rows: Record<string, Movie[]>
  currentMovie: Movie | null
  commentsByMovie: Record<number, MovieComment[]>
  searchResults: Movie[]
  loading: boolean
  error: string | null
  searchQuery: string
}

export const useMoviesStore = defineStore('movies', {
  state: (): MoviesState => ({
    clientReady: false,
    all: [],
    featured: null,
    rows: {},
    currentMovie: null,
    commentsByMovie: {},
    searchResults: [],
    loading: false,
    error: null,
    searchQuery: '',
  }),

  getters: {
    getMovieById: (state) => (id: number) => state.all.find((m) => m.id === id),
    moviesByCategory: (state) => (category: string) =>
      state.all.filter((m) => m.category.includes(category)),
    onlyMovies: (state) => state.all.filter((m) => m.type === 'movie'),
    onlySeries: (state) => state.all.filter((m) => m.type === 'series'),
    getCommentsByMovieId: (state) => (movieId: number): MovieComment[] =>
      state.commentsByMovie[movieId] ?? [],
    allUserComments: (state): MovieComment[] => {
      const list: MovieComment[] = []
      for (const [mId, items] of Object.entries(state.commentsByMovie)) {
        for (const c of items) {
          list.push({ ...c, movieId: c.movieId || Number(mId) })
        }
      }
      return list.sort((a, b) => b.id - a.id)
    },
    getCommentsByUser: (state) => (userId?: number, userName?: string): MovieComment[] => {
      const list: MovieComment[] = []
      for (const [mId, items] of Object.entries(state.commentsByMovie)) {
        for (const c of items) {
          const matchById = userId != null && c.userId === userId
          const matchByName = c.userId == null && !!userName && c.user === userName
          if (matchById || matchByName) {
            list.push({ ...c, movieId: c.movieId || Number(mId) })
          }
        }
      }
      return list.sort((a, b) => b.id - a.id)
    },
  },

  actions: {
    // ───────── دریافت لیست فیلم‌ها از بک‌اند ─────────
    async loadAll(force = false) {
      if (this.all.length > 0 && !force) return

      this.loading = true
      this.error = null
      const api = useApi()

      try {
        const res = await api.get<{ movies?: Movie[] } | Movie[]>('/movies', { page: 1, pageSize: 100 })
        this.all = Array.isArray(res) ? res : (res.movies ?? [])
        this._buildState()
        if (import.meta.client) this.clientReady = true
      } catch (e: any) {
        console.error('Failed to load movies:', e)
        this.error = e?.message || 'خطا در دریافت لیست فیلم‌ها از سرور'
      } finally {
        this.loading = false
      }
    },

    async initClient() {
      if (!import.meta.client || this.clientReady) return
      this.clientReady = true
    },

    async ensureReady() {
      await this.loadAll()
      await this.initClient()
    },

    // ───────── مدیریت نظرات کاربران (متصل به SQL Server) ─────────
    async loadComments(movieId: number) {
      const api = useApi()
      try {
        const list = await api.get<MovieComment[]>(`/movies/${movieId}/comments`)
        this.commentsByMovie = { ...this.commentsByMovie, [movieId]: list }
      } catch (e) {
        console.error('Failed to load comments from API:', e)
      }
    },

    async loadUserComments() {
      const api = useApi()
      try {
        const list = await api.get<MovieComment[]>('/comments/me')
        const grouped: Record<number, MovieComment[]> = {}
        for (const c of list) {
          if (!grouped[c.movieId]) grouped[c.movieId] = []
          grouped[c.movieId].push(c)
        }
        this.commentsByMovie = grouped
      } catch (e) {
        console.error('Failed to load user comments from API:', e)
      }
    },

    // دریافت تمام نظرات کاربران برای پنل مدیریت
    async loadAllComments() {
      const api = useApi()
      try {
        const list = await api.get<MovieComment[]>('/comments')
        const grouped: Record<number, MovieComment[]> = {}
        for (const c of list) {
          if (!grouped[c.movieId]) grouped[c.movieId] = []
          grouped[c.movieId].push(c)
        }
        this.commentsByMovie = grouped
      } catch (e) {
        console.error('Failed to load all comments from API:', e)
      }
    },

    async addComment(
      movieId: number,
      payload: { userId?: number; user: string; avatar?: string; rating: number; text: string },
    ): Promise<MovieComment> {
      const api = useApi()
      const created = await api.post<MovieComment>(`/movies/${movieId}/comments`, payload)
      if (!this.commentsByMovie[movieId]) this.commentsByMovie[movieId] = []
      this.commentsByMovie[movieId].unshift(created)
      return created
    },

    async updateComment(
      movieId: number,
      commentId: number,
      payload: { rating: number; text: string },
    ): Promise<MovieComment | null> {
      const api = useApi()
      const updated = await api.put<MovieComment>(`/movies/${movieId}/comments/${commentId}`, payload)
      const list = this.commentsByMovie[movieId] ?? []
      const idx = list.findIndex((c) => c.id === commentId)
      if (idx !== -1) list[idx] = updated
      return updated
    },

    async deleteComment(movieId: number, commentId: number): Promise<void> {
      const api = useApi()
      await api.del(`/movies/${movieId}/comments/${commentId}`)
      if (this.commentsByMovie[movieId]) {
        this.commentsByMovie[movieId] = this.commentsByMovie[movieId].filter((c) => c.id !== commentId)
      }
    },

    async replyToComment(
      movieId: number,
      commentId: number,
      payload: { adminName: string; text: string },
    ): Promise<AdminReply> {
      const api = useApi()
      const saved = await api.post<AdminReply>(`/movies/${movieId}/comments/${commentId}/reply`, payload)
      const list = this.commentsByMovie[movieId] ?? []
      const target = list.find((c) => c.id === commentId)
      if (target) target.adminReply = saved
      return saved
    },

    async deleteAdminReply(movieId: number, commentId: number): Promise<void> {
      const api = useApi()
      await api.del(`/movies/${movieId}/comments/${commentId}/reply`)
      const list = this.commentsByMovie[movieId] ?? []
      const idx = list.findIndex((c) => c.id === commentId)
      if (idx !== -1) {
        const nextList = [...list]
        const { adminReply: _removed, ...rest } = nextList[idx]
        nextList[idx] = rest
        this.commentsByMovie = { ...this.commentsByMovie, [movieId]: nextList }
      }
    },

    // ───────── مدیریت (پنل ادمین) ─────────
    async addMovie(data: Omit<Movie, 'id'>): Promise<Movie> {
      const api = useApi()
      const created = await api.post<Movie>('/movies', data)
      this.all.unshift(created)
      this._buildState()
      return created
    },

    async updateMovie(movie: Movie): Promise<void> {
      const api = useApi()
      const updated = await api.put<Movie>(`/movies/${movie.id}`, movie)
      const idx = this.all.findIndex((m) => m.id === movie.id)
      if (idx !== -1) this.all[idx] = updated ?? movie
      this._buildState()
    },

    async deleteMovie(id: number): Promise<void> {
      const api = useApi()
      await api.del(`/movies/${id}`)
      this.all = this.all.filter((m) => m.id !== id)
      this._buildState()
    },

    async deleteAllMovies(): Promise<void> {
      const api = useApi()
      await api.del('/movies/all')
      this.all = []
      this.currentMovie = null
      this.searchResults = []
      this._buildState()
    },

    _buildState() {
      const featuredCandidates = this.all.filter((m) => m.category.includes('featured'))
      this.featured = featuredCandidates[0] ?? this.all[0] ?? null

      const categories: Record<string, string> = {
        cinema_now: 'در حال پخش در سینماها',
        popular_series: 'سریال‌های پرطرفدار',
        iranian_top: 'فیلم‌های ایرانی برتر',
        suggested: 'پیشنهاد ما برای شما',
        new: 'جدیدترین‌ها',
      }

      for (const [key] of Object.entries(categories)) {
        this.rows[key] = this.all.filter((m) => m.category.includes(key))
      }
    },

    async fetchById(id: number) {
      const api = useApi()
      try {
        this.currentMovie = await api.get<Movie>(`/movies/${id}`)
      } catch {
        this.currentMovie = this.all.find((m) => m.id === id) ?? null
      }
    },

    async search(query: string) {
      this.searchQuery = query
      if (!query.trim()) {
        this.searchResults = []
        return
      }

      const api = useApi()
      this.loading = true
      try {
        const res = await api.get<{ movies?: Movie[] } | Movie[]>('/movies', {
          search: query.trim(),
          page: 1,
          pageSize: 50,
        })
        this.searchResults = Array.isArray(res) ? res : (res.movies ?? [])
      } catch (e) {
        console.error('Search API failed:', e)
        this.searchResults = []
      } finally {
        this.loading = false
      }
    },
  },
})
