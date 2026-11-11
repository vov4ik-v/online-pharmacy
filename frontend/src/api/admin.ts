import { api } from './client'
import type { AdminCategory, AdminDashboard, AdminProduct, SaveProductPayload } from './types'

export const adminApi = {
  dashboard: (signal?: AbortSignal) => api.get<AdminDashboard>('/admin/dashboard', signal),

  product: (id: number, signal?: AbortSignal) => api.get<AdminProduct>(`/admin/products/${id}`, signal),
  createProduct: (payload: SaveProductPayload) => api.post<AdminProduct>('/admin/products', payload),
  updateProduct: (id: number, payload: SaveProductPayload) => api.put<AdminProduct>(`/admin/products/${id}`, payload),
  deleteProduct: (id: number) => api.delete<void>(`/admin/products/${id}`),

  categories: (signal?: AbortSignal) => api.get<AdminCategory[]>('/admin/categories', signal),
  createCategory: (payload: { name: string; slug: string; parentId?: number | null }) =>
    api.post<AdminCategory>('/admin/categories', payload),
  updateCategory: (id: number, payload: { name: string; slug: string; parentId?: number | null }) =>
    api.put<AdminCategory>(`/admin/categories/${id}`, payload),
  deleteCategory: (id: number) => api.delete<void>(`/admin/categories/${id}`),

  createManufacturer: (payload: { name: string; country: string }) => api.post<number>('/admin/manufacturers', payload),
  updateManufacturer: (id: number, payload: { name: string; country: string }) =>
    api.put<void>(`/admin/manufacturers/${id}`, payload),
  deleteManufacturer: (id: number) => api.delete<void>(`/admin/manufacturers/${id}`),
}

export function flattenCategories(categories: AdminCategory[]) {
  const byParent = new Map<number | null, AdminCategory[]>()
  for (const c of categories) byParent.set(c.parentId, [...(byParent.get(c.parentId) ?? []), c])
  const result: { category: AdminCategory; depth: number }[] = []
  const walk = (parentId: number | null, depth: number) => {
    for (const c of (byParent.get(parentId) ?? []).sort((a, b) => a.name.localeCompare(b.name, 'uk'))) {
      result.push({ category: c, depth })
      walk(c.id, depth + 1)
    }
  }
  walk(null, 0)
  return result
}
