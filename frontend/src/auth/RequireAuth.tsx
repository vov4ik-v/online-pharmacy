import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router'
import type { UserRole } from '../api/types'
import { useAuth } from './useAuth'

interface Props {
  roles?: UserRole[]
  children: ReactNode
}

export function RequireAuth({ roles, children }: Props) {
  const { user, initializing } = useAuth()
  const location = useLocation()

  if (initializing) return <p className="status">Завантаження…</p>
  if (!user) return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
  if (roles && !roles.includes(user.role)) return <Navigate to="/" replace />
  return children
}
