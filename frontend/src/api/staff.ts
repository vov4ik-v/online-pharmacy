import { api, toQueryString } from './client'
import type {
  DeliveryMethod,
  Order,
  OrderAction,
  OrderStatus,
  PagedResult,
  Pharmacy,
  PharmacyStockItem,
  StaffOrderListItem,
} from './types'

export interface StaffOrderSearch {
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

export const staffApi = {
  orders: (params: StaffOrderSearch, signal?: AbortSignal) =>
    api.get<PagedResult<StaffOrderListItem>>(`/staff/orders${toQueryString({ ...params })}`, signal),
  order: (id: number, signal?: AbortSignal) => api.get<Order>(`/staff/orders/${id}`, signal),
  applyAction: (id: number, action: OrderAction, comment?: string) =>
    api.post<Order>(`/staff/orders/${id}/actions`, { action, comment }),
  reviewPrescription: (id: number, approve: boolean, comment?: string) =>
    api.post<Order>(`/staff/orders/${id}/prescription`, { approve, comment }),
  myPharmacy: (signal?: AbortSignal) => api.get<Pharmacy>('/pharmacist/pharmacy', signal),
  stocks: (params: StockSearch, signal?: AbortSignal) =>
    api.get<PagedResult<PharmacyStockItem>>(`/pharmacist/stocks${toQueryString({ ...params })}`, signal),
  setStock: (productId: number, quantity: number) =>
    api.put<PharmacyStockItem>(`/pharmacist/stocks/${productId}`, { quantity }),
}
