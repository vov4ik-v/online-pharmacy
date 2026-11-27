import { api, toQueryString } from './client'
import type {
  AdminCustomer,
  AdminOrderListItem,
  DeliveryMethod,
  Order,
  OrderAction,
  OrderStatus,
  AdminPromotion,
  CustomerCategory,
  SavePromotionPayload,
  AdminCategory,
  AdminPharmacy,
  AdminProduct,
  PagedResult,
  PharmacyStockItem,
  SavePharmacyPayload,
  SaveProductPayload,
} from './types'

export interface AdminOrderSearch {
  status?: OrderStatus
  deliveryMethod?: DeliveryMethod
  search?: string
  pharmacyId?: number
  prescriptionPending?: boolean
  page?: number
  pageSize?: number
}

export interface StockSearch {
  search?: string
  lowOnly?: boolean
  page?: number
  pageSize?: number
}

export const adminApi = {
  orders: (params: AdminOrderSearch, signal?: AbortSignal) =>
    api.get<PagedResult<AdminOrderListItem>>(`/admin/orders${toQueryString({ ...params })}`, signal),
  order: (id: number, signal?: AbortSignal) => api.get<Order>(`/admin/orders/${id}`, signal),
  applyAction: (id: number, action: OrderAction, comment?: string) =>
    api.post<Order>(`/admin/orders/${id}/actions`, { action, comment }),
  reviewPrescription: (id: number, approve: boolean, comment?: string) =>
    api.post<Order>(`/admin/orders/${id}/prescription`, { approve, comment }),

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
