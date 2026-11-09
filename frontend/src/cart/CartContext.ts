import { createContext } from 'react'
import type { Cart } from '../api/types'

export const MAX_QUANTITY_PER_ITEM = 10

export interface CartContextValue {
  cart: Cart | null
  enabled: boolean
  loading: boolean
  busy: boolean
  add: (productId: number, quantity?: number) => Promise<void>
  changeQuantity: (productId: number, quantity: number) => Promise<void>
  remove: (productId: number) => Promise<void>
  clear: () => Promise<void>
  reload: () => Promise<void>
}

export const CartContext = createContext<CartContextValue | null>(null)
