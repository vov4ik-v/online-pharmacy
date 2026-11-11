import { createContext } from 'react'
import type { LoginPayload, RegisterPayload, UpdateProfilePayload } from '../api/auth'
import type { User } from '../api/types'

export interface AuthContextValue {
  user: User | null
  initializing: boolean
  login: (payload: LoginPayload) => Promise<User>
  register: (payload: RegisterPayload) => Promise<User>
  logout: () => void
  updateProfile: (payload: UpdateProfilePayload) => Promise<User>
}

export const AuthContext = createContext<AuthContextValue | null>(null)
