import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { subscriptionsApi } from '../../api/notifications'
import { useAuth } from '../../auth/useAuth'

export function NotifyWhenAvailable({ productId }: { productId: number }) {
  const { user } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [done, setDone] = useState(false)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)

  if (user && user.role !== 'Customer') return null

  const subscribe = async () => {
    if (!user) {
      navigate('/login', { state: { from: location.pathname } })
      return
    }
    setBusy(true)
    setError(null)
    try {
      await subscriptionsApi.subscribe(productId)
      setDone(true)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося підписатися')
    } finally {
      setBusy(false)
    }
  }

  if (done)
    return (
      <p className="notice notice--info">
        Ми повідомимо, щойно товар з’явиться в будь-якій аптеці. Сповіщення прийде в{' '}
        <Link to="/notifications">розділ сповіщень</Link> і на email.
      </p>
    )

  return (
    <div className="add-to-cart">
      <button type="button" className="button button--ghost" disabled={busy} onClick={subscribe}>
        🔔 Повідомити, коли з’явиться
      </button>
      {error && <p className="field__error">{error}</p>}
    </div>
  )
}
