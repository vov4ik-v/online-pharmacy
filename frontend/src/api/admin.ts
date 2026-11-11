import { api } from './client'
import type { AdminDashboard } from './types'

export const adminApi = {
  dashboard: (signal?: AbortSignal) => api.get<AdminDashboard>('/admin/dashboard', signal),
}
