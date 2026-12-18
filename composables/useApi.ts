// iranflix/composables/useApi.ts — لایه مرکزی ارتباط با ASP.NET Core API
import { useRuntimeConfig } from '#app'

const TOKEN_KEY = 'iranflix_jwt_token_v1'

export interface ApiRequestOptions {
  method?: 'GET' | 'POST' | 'PUT' | 'PATCH' | 'DELETE'
  body?: Record<string, any> | any[]
  query?: Record<string, any>
  headers?: Record<string, string>
}

export function getAuthToken(): string | null {
  if (!import.meta.client) return null
  return localStorage.getItem(TOKEN_KEY)
}

export function setAuthToken(token: string | null) {
  if (!import.meta.client) return
  if (token) localStorage.setItem(TOKEN_KEY, token)
  else localStorage.removeItem(TOKEN_KEY)
}

export const useApi = () => {
  const config = useRuntimeConfig()
  const baseURL = (config.public.apiBase as string) || 'http://localhost:5257/api'
  const useBackend = Boolean(config.public.useBackend)

  async function request<T>(endpoint: string, options: ApiRequestOptions = {}): Promise<T> {
    const token = getAuthToken()
    const headers: Record<string, string> = {
      Accept: 'application/json',
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers ?? {}),
    }

    try {
      return await $fetch<T>(endpoint, {
        baseURL,
        method: options.method ?? 'GET',
        body: options.body,
        query: options.query,
        headers,
      })
    } catch (err: any) {
      const status = err?.response?.status ?? err?.statusCode
      if (status === 401 && import.meta.client) {
        setAuthToken(null)
      }
      const message =
        err?.data?.message ||
        err?.data?.title ||
        err?.message ||
        'خطا در ارتباط با سرور. لطفاً دوباره تلاش کنید.'
      throw new Error(message)
    }
  }

  return {
    baseURL,
    useBackend,
    request,
    get: <T>(url: string, query?: Record<string, any>) => request<T>(url, { method: 'GET', query }),
    post: <T>(url: string, body?: Record<string, any>) => request<T>(url, { method: 'POST', body }),
    put: <T>(url: string, body?: Record<string, any>) => request<T>(url, { method: 'PUT', body }),
    del: <T>(url: string) => request<T>(url, { method: 'DELETE' }),
  }
}
