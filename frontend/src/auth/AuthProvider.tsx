import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { authApi, type LoginPayload, type RegisterPayload, type UpdateProfilePayload } from '../api/auth'
import { onUnauthorized } from '../api/client'
import { tokenStorage } from '../api/tokenStorage'
import type { AuthResult, User } from '../api/types'
import { AuthContext, type AuthContextValue } from './AuthContext'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [initializing, setInitializing] = useState(() => tokenStorage.get() !== null)

  const logout = useCallback(() => {
    tokenStorage.clear()
    setUser(null)
  }, [])

  useEffect(() => {
    onUnauthorized(logout)
    return () => onUnauthorized(null)
  }, [logout])

  useEffect(() => {
    if (!tokenStorage.get()) return
    const controller = new AbortController()
    authApi
      .me(controller.signal)
      .then(setUser)
      .catch(() => {
        if (!controller.signal.aborted) tokenStorage.clear()
      })
      .finally(() => {
        if (!controller.signal.aborted) setInitializing(false)
      })
    return () => controller.abort()
  }, [])

  const applyResult = useCallback((result: AuthResult) => {
    tokenStorage.set(result.token)
    setUser(result.user)
    return result.user
  }, [])

  const login = useCallback(async (payload: LoginPayload) => applyResult(await authApi.login(payload)), [applyResult])

  const register = useCallback(
    async (payload: RegisterPayload) => applyResult(await authApi.register(payload)),
    [applyResult],
  )

  const updateProfile = useCallback(async (payload: UpdateProfilePayload) => {
    const updated = await authApi.updateMe(payload)
    setUser(updated)
    return updated
  }, [])

  const value = useMemo<AuthContextValue>(
    () => ({ user, initializing, login, register, logout, updateProfile }),
    [user, initializing, login, register, logout, updateProfile],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
