import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { notificationsApi } from '../api/notifications'
import { onNotificationsChanged } from './events'

const POLL_INTERVAL = 30_000

export function NotificationBell({ userId }: { userId: number }) {
  const [count, setCount] = useState(0)

  useEffect(() => {
    let controller = new AbortController()
    const load = () => {
      controller.abort()
      controller = new AbortController()
      notificationsApi
        .unreadCount(controller.signal)
        .then(setCount)
        .catch(() => undefined)
    }
    load()
    const timer = setInterval(load, POLL_INTERVAL)
    const unsubscribe = onNotificationsChanged(load)
    return () => {
      controller.abort()
      clearInterval(timer)
      unsubscribe()
    }
  }, [userId])

  return (
    <Link to="/notifications" className="header__cart" aria-label={`Сповіщення, непрочитаних: ${count}`}>
      <span aria-hidden="true">🔔</span>
      {count > 0 && <span className="header__cart-badge">{count > 99 ? '99+' : count}</span>}
    </Link>
  )
}
