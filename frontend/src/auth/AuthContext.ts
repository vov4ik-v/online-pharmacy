import { createContext } from 'react'
import type { LoginPayload, RegisterPayload } from '../api/auth'
import type { User } from '../api/types'

export interface AuthContextValue {
  user: User | null
  initializing: boolean
  login: (payload: LoginPayload) => Promise<User>
  register: (payload: RegisterPayload) => Promise<User>
  logout: () => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)
