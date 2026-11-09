import { api } from './client'
import type { Cart } from './types'

export const cartApi = {
  get: (signal?: AbortSignal) => api.get<Cart>('/cart', signal),
  add: (productId: number, quantity = 1) => api.post<Cart>('/cart/items', { productId, quantity }),
  changeQuantity: (productId: number, quantity: number) => api.put<Cart>(`/cart/items/${productId}`, { quantity }),
  remove: (productId: number) => api.delete<Cart>(`/cart/items/${productId}`),
  clear: () => api.delete<Cart>('/cart'),
}
