import { api } from './client'
import type { AuthResult, User } from './types'

export interface RegisterPayload {
  email: string
  password: string
  fullName: string
  phone?: string
}

export interface LoginPayload {
  email: string
  password: string
}

export interface UpdateProfilePayload {
  fullName: string
  phone?: string
  deliveryCity?: string
  deliveryAddress?: string
}

export const authApi = {
  register: (payload: RegisterPayload) => api.post<AuthResult>('/auth/register', payload),
  login: (payload: LoginPayload) => api.post<AuthResult>('/auth/login', payload),
  me: (signal?: AbortSignal) => api.get<User>('/auth/me', signal),
  updateMe: (payload: UpdateProfilePayload) => api.put<User>('/auth/me', payload),
}
