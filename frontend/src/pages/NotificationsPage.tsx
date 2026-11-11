import { useState } from 'react'
import { useNavigate } from 'react-router'
import { notificationsApi } from '../api/notifications'
import type { AppNotification, NotificationType } from '../api/types'
import { useApi } from '../api/useApi'
import { Pagination } from '../components/Pagination'
import { StatusMessage } from '../components/StatusMessage'
import { notifyNotificationsChanged } from '../notifications/events'

const icons: Record<NotificationType, string> = {
  OrderStatusChanged: '📦',
  BackInStock: '✅',
  BonusAccrued: '🎁',
  Promotion: '🏷️',
  MedicationReminder: '⏰',
}

const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium', timeStyle: 'short' })

export function NotificationsPage() {
  const navigate = useNavigate()
  const [unreadOnly, setUnreadOnly] = useState(false)
  const [page, setPage] = useState(1)
  const [version, setVersion] = useState(0)
  const [readIds, setReadIds] = useState<Set<number>>(new Set())

  const { data, loading, error } = useApi(
    (signal) => notificationsApi.list({ unreadOnly, page, pageSize: 20 }, signal),
    `notifications-${unreadOnly}-${page}-${version}`,
  )

  const isRead = (n: AppNotification) => n.isRead || readIds.has(n.id)
  const unread = Math.max(
    0,
    (data?.unreadCount ?? 0) - (data?.items.items.filter((n) => !n.isRead && readIds.has(n.id)).length ?? 0),
  )

  const open = async (n: AppNotification) => {
    if (!isRead(n)) {
      setReadIds((ids) => new Set(ids).add(n.id))
      await notificationsApi.markRead(n.id).catch(() => undefined)
      notifyNotificationsChanged()
    }
    if (n.link) navigate(n.link)
  }

  const markAll = async () => {
    await notificationsApi.markAllRead()
    setReadIds(new Set())
    setVersion((v) => v + 1)
    notifyNotificationsChanged()
  }

  return (
    <section className="notifications">
      <div className="page-head">
        <h1>Сповіщення</h1>
        <div className="notifications__tools">
          <label className="checkbox">
            <input
              type="checkbox"
              checked={unreadOnly}
              onChange={(e) => {
                setUnreadOnly(e.target.checked)
                setPage(1)
              }}
            />
            Лише непрочитані
          </label>
          <button
            type="button"
            className="button button--small button--ghost"
            disabled={unread === 0}
            onClick={markAll}
          >
            Позначити всі прочитаними
          </button>
        </div>
      </div>

      <StatusMessage
        loading={loading && !data}
        error={error}
        empty={data?.items.items.length === 0}
        emptyText={unreadOnly ? 'Непрочитаних сповіщень немає.' : 'Сповіщень поки немає.'}
      />

      {data && data.items.items.length > 0 && (
        <ul className="notification-list">
          {data.items.items.map((n) => (
            <li key={n.id}>
              <button
                type="button"
                className={isRead(n) ? 'notification' : 'notification notification--unread'}
                onClick={() => open(n)}
              >
                <span className="notification__icon" aria-hidden="true">
                  {icons[n.type]}
                </span>
                <span className="notification__body">
                  <span className="notification__title">{n.title}</span>
                  <span className="notification__message">{n.message}</span>
                  <span className="notification__date muted">{dateFormat.format(new Date(n.createdAt))}</span>
                </span>
              </button>
            </li>
          ))}
        </ul>
      )}

      {data && <Pagination page={data.items.page} totalPages={data.items.totalPages} onChange={setPage} />}
    </section>
  )
}
