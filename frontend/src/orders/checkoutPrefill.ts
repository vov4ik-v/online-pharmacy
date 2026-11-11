import type { Order } from '../api/types'

const KEY = 'pharmacy.checkout.prefill'

export type CheckoutPrefill = Order['delivery']

export function saveCheckoutPrefill(value: CheckoutPrefill) {
  try {
    sessionStorage.setItem(KEY, JSON.stringify(value))
  } catch {
    return
  }
}

export function readCheckoutPrefill(): CheckoutPrefill | null {
  try {
    const raw = sessionStorage.getItem(KEY)
    return raw ? (JSON.parse(raw) as CheckoutPrefill) : null
  } catch {
    return null
  }
}

export function clearCheckoutPrefill() {
  try {
    sessionStorage.removeItem(KEY)
  } catch {
    return
  }
}
