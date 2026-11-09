import { api } from './client'
import type { LoyaltyCard, LoyaltyRules } from './types'

export const loyaltyApi = {
  me: (signal?: AbortSignal) => api.get<LoyaltyCard>('/loyalty/me', signal),
  categories: (signal?: AbortSignal) => api.get<LoyaltyRules[]>('/loyalty/categories', signal),
}
