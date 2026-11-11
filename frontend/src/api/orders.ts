import { api } from './client'
import type { CheckoutPayload, CheckoutPreview, Order, OrderListItem } from './types'

export const ordersApi = {
  preview: (payload: CheckoutPayload) => api.post<CheckoutPreview>('/orders/preview', payload),
  place: (payload: CheckoutPayload) => api.post<Order>('/orders', payload),
  list: (signal?: AbortSignal) => api.get<OrderListItem[]>('/orders', signal),
  get: (id: number, signal?: AbortSignal) => api.get<Order>(`/orders/${id}`, signal),
  cancel: (id: number, reason: string) => api.post<Order>(`/orders/${id}/cancel`, { reason }),
}
