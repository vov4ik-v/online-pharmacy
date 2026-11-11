import { api, toQueryString } from './client'
import type { DeliveryMethod, Order, OrderAction, OrderStatus, PagedResult, StaffOrderListItem } from './types'

export interface StaffOrderSearch {
  status?: OrderStatus
  deliveryMethod?: DeliveryMethod
  search?: string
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
}
