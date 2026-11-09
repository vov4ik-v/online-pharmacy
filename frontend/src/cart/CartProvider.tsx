import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { cartApi } from '../api/cart'
import type { Cart } from '../api/types'
import { useAuth } from '../auth/useAuth'
import { CartContext, type CartContextValue } from './CartContext'

export function CartProvider({ children }: { children: ReactNode }) {
  const { user } = useAuth()
  const enabled = user?.role === 'Customer'
  const userId = user?.id
  const [cart, setCart] = useState<Cart | null>(null)
  const [loading, setLoading] = useState(false)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    if (!enabled) {
      setCart(null)
      return
    }
    const controller = new AbortController()
    setLoading(true)
    cartApi
      .get(controller.signal)
      .then(setCart)
      .catch(() => {
        if (!controller.signal.aborted) setCart(null)
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false)
      })
    return () => controller.abort()
  }, [enabled, userId])

  const run = useCallback(async (action: () => Promise<Cart>) => {
    setBusy(true)
    try {
      setCart(await action())
    } finally {
      setBusy(false)
    }
  }, [])

  const add = useCallback((productId: number, quantity = 1) => run(() => cartApi.add(productId, quantity)), [run])
  const changeQuantity = useCallback(
    (productId: number, quantity: number) => run(() => cartApi.changeQuantity(productId, quantity)),
    [run],
  )
  const remove = useCallback((productId: number) => run(() => cartApi.remove(productId)), [run])
  const clear = useCallback(() => run(() => cartApi.clear()), [run])
  const reload = useCallback(() => run(() => cartApi.get()), [run])

  const value = useMemo<CartContextValue>(
    () => ({ cart, enabled, loading, busy, add, changeQuantity, remove, clear, reload }),
    [cart, enabled, loading, busy, add, changeQuantity, remove, clear, reload],
  )

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>
}
