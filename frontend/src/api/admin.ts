import { api, toQueryString } from './client'
import type { StockSearch } from './staff'
import type {
  AdminCustomer,
  AdminPromotion,
  CustomerCategory,
  SavePromotionPayload,
  AdminCategory,
  AdminDashboard,
  AdminPharmacy,
  AdminProduct,
  PagedResult,
  Pharmacist,
  PharmacyStockItem,
  ReportInfo,
  ReportResult,
  SavePharmacyPayload,
  SaveProductPayload,
} from './types'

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

  pharmacies: (signal?: AbortSignal) => api.get<AdminPharmacy[]>('/admin/pharmacies', signal),
  createPharmacy: (payload: SavePharmacyPayload) => api.post<number>('/admin/pharmacies', payload),
  updatePharmacy: (id: number, payload: SavePharmacyPayload) => api.put<void>(`/admin/pharmacies/${id}`, payload),
  deletePharmacy: (id: number) => api.delete<void>(`/admin/pharmacies/${id}`),

  pharmacists: (signal?: AbortSignal) => api.get<Pharmacist[]>('/admin/pharmacists', signal),
  createPharmacist: (payload: {
    email: string
    password: string
    fullName: string
    phone?: string
    pharmacyId: number
  }) => api.post<number>('/admin/pharmacists', payload),
  updatePharmacist: (id: number, payload: { fullName: string; phone?: string; pharmacyId: number }) =>
    api.put<void>(`/admin/pharmacists/${id}`, payload),
  deletePharmacist: (id: number) => api.delete<void>(`/admin/pharmacists/${id}`),

  stocks: (pharmacyId: number, params: StockSearch, signal?: AbortSignal) =>
    api.get<PagedResult<PharmacyStockItem>>(
      `/admin/pharmacies/${pharmacyId}/stocks${toQueryString({ ...params })}`,
      signal,
    ),
  setStock: (pharmacyId: number, productId: number, quantity: number) =>
    api.put<PharmacyStockItem>(`/admin/pharmacies/${pharmacyId}/stocks/${productId}`, { quantity }),

  promotions: (signal?: AbortSignal) => api.get<AdminPromotion[]>('/admin/promotions', signal),
  createPromotion: (payload: SavePromotionPayload) => api.post<AdminPromotion>('/admin/promotions', payload),
  updatePromotion: (id: number, payload: SavePromotionPayload) =>
    api.put<AdminPromotion>(`/admin/promotions/${id}`, payload),
  setPromotionEnabled: (id: number, enabled: boolean) =>
    api.patch<AdminPromotion>(`/admin/promotions/${id}/enabled`, { enabled }),
  deletePromotion: (id: number) => api.delete<void>(`/admin/promotions/${id}`),

  customers: (params: { search?: string; category?: CustomerCategory; page?: number }, signal?: AbortSignal) =>
    api.get<PagedResult<AdminCustomer>>(`/admin/customers${toQueryString({ ...params })}`, signal),
  setCustomerCategory: (id: number, category: CustomerCategory) =>
    api.put<void>(`/admin/customers/${id}/category`, { category }),
  adjustBonuses: (id: number, amount: number, reason: string) =>
    api.post<number>(`/admin/customers/${id}/bonuses`, { amount, reason }),

  reports: (signal?: AbortSignal) => api.get<ReportInfo[]>('/admin/reports', signal),
  report: (code: string, params: ReportParams, signal?: AbortSignal) =>
    api.get<ReportResult>(`/admin/reports/${code}${toQueryString({ ...params })}`, signal),
  reportCsv: (code: string, params: ReportParams) =>
    api.download(`/admin/reports/${code}/csv${toQueryString({ ...params })}`),
}

export interface ReportParams {
  from?: string
  to?: string
  limit?: number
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
