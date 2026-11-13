import { useState } from 'react'
import { Link, useParams } from 'react-router'
import { ApiError } from '../../api/client'
import { staffApi } from '../../api/staff'
import type { Order, OrderAction } from '../../api/types'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'
import {
  deliveryMethodNames,
  orderActionNames,
  orderStatusNames,
  paymentMethodNames,
  paymentStatusNames,
  prescriptionStatusNames,
} from '../../orders/labels'
import { useDocumentTitle } from '../../hooks/useDocumentTitle'
import { formatPrice } from '../../utils/format'
import { NotFoundPage } from '../NotFoundPage'

const dateTime = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'short', timeStyle: 'short' })
const date = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium' })

export function StaffOrderPage() {
  const id = Number(useParams().id)
  const loaded = useApi((signal) => staffApi.order(id, signal), `staff-order-${id}`)
  const [updated, setUpdated] = useState<Order | null>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [cancelling, setCancelling] = useState(false)
  const [cancelReason, setCancelReason] = useState('')
  const [rejecting, setRejecting] = useState(false)
  const [rejectReason, setRejectReason] = useState('')

  const order = updated ?? loaded.data
  useDocumentTitle(order ? `Замовлення ${order.number}` : null)

  if (!Number.isInteger(id) || (loaded.error instanceof ApiError && loaded.error.status === 404))
    return <NotFoundPage />
  if (!order) return <StatusMessage loading={loaded.loading} error={loaded.error} />

  const run = async (action: () => Promise<Order>) => {
    setBusy(true)
    setError(null)
    try {
      setUpdated(await action())
      setCancelling(false)
      setRejecting(false)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося виконати дію')
    } finally {
      setBusy(false)
    }
  }

  const apply = (action: OrderAction, comment?: string) => run(() => staffApi.applyAction(order.id, action, comment))
  const rx = order.prescription
  const needsReview = order.requiresPrescription && rx?.status !== 'Approved'
  const forwardActions = order.availableActions.filter((a) => a !== 'Cancel')

  return (
    <article className="order-page staff-order">
      <Link to="/staff/orders">← До списку замовлень</Link>
      <div className="page-head">
        <h1>Замовлення {order.number}</h1>
        <span className={`order-status order-status--${order.status.toLowerCase()}`}>
          {orderStatusNames[order.status]}
        </span>
      </div>

      {(forwardActions.length > 0 || order.availableActions.includes('Cancel')) && (
        <section className="card staff-order__actions">
          <div className="staff-order__buttons">
            {forwardActions.map((a) => (
              <button
                key={a}
                type="button"
                className="button"
                disabled={busy || (a === 'Confirm' && needsReview)}
                onClick={() => apply(a)}
              >
                {orderActionNames[a]}
              </button>
            ))}
            {order.availableActions.includes('Cancel') && !cancelling && (
              <button type="button" className="button button--ghost" onClick={() => setCancelling(true)}>
                Скасувати замовлення
              </button>
            )}
          </div>
          {forwardActions.includes('Confirm') && needsReview && (
            <p className="form__hint">Щоб підтвердити замовлення, спершу перевірте рецепт.</p>
          )}
          {cancelling && (
            <div className="inline-form">
              <input
                className="input"
                placeholder="Причина скасування"
                value={cancelReason}
                maxLength={300}
                onChange={(e) => setCancelReason(e.target.value)}
              />
              <button
                type="button"
                className="button button--danger"
                disabled={busy || cancelReason.trim().length < 3}
                onClick={() => apply('Cancel', cancelReason.trim())}
              >
                Скасувати
              </button>
              <button type="button" className="button button--ghost" onClick={() => setCancelling(false)}>
                Назад
              </button>
            </div>
          )}
          {error && <p className="status status--error">{error}</p>}
        </section>
      )}

      <div className="order-page__grid">
        <section className="card">
          <h3>Товари</h3>
          <div className="table-wrap">
            <table className="table">
              <tbody>
                {order.items.map((i) => (
                  <tr key={i.productId}>
                    <td>
                      {i.name} {i.requiresPrescription && <span className="badge badge--rx">Rx</span>}
                    </td>
                    <td className="table__num">{i.quantity} шт.</td>
                    <td className="table__num">{formatPrice(i.lineTotal)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <dl className="summary order-page__summary">
            {order.bonusesRedeemed > 0 && (
              <>
                <dt>Оплачено бонусами</dt>
                <dd>{formatPrice(order.bonusesRedeemed)}</dd>
              </>
            )}
            <dt>Доставка</dt>
            <dd>{order.deliveryFee > 0 ? formatPrice(order.deliveryFee) : 'безкоштовно'}</dd>
            <dt className="summary__total">До сплати</dt>
            <dd className="summary__total">{formatPrice(order.total)}</dd>
          </dl>
        </section>

        <section className="card">
          <h3>Клієнт і отримання</h3>
          <dl className="details">
            <dt>Клієнт</dt>
            <dd>
              {order.customerName}
              <br />
              <span className="muted">{order.customerEmail}</span>
            </dd>
            <dt>Отримувач</dt>
            <dd>
              {order.delivery.recipientName}, {order.delivery.recipientPhone}
            </dd>
            <dt>Спосіб</dt>
            <dd>{deliveryMethodNames[order.delivery.method]}</dd>
            <dt>{order.delivery.method === 'Pickup' ? 'Аптека' : 'Адреса'}</dt>
            <dd>
              {order.delivery.method === 'Pickup'
                ? order.delivery.pharmacyName
                : `${order.delivery.city}, ${order.delivery.address}`}
            </dd>
            {order.payment && (
              <>
                <dt>Оплата</dt>
                <dd>
                  {paymentMethodNames[order.payment.method]}, {paymentStatusNames[order.payment.status]}
                </dd>
              </>
            )}
            {order.comment && (
              <>
                <dt>Коментар</dt>
                <dd>{order.comment}</dd>
              </>
            )}
            {order.cancellationReason && (
              <>
                <dt>Причина скасування</dt>
                <dd>{order.cancellationReason}</dd>
              </>
            )}
          </dl>
        </section>

        {order.requiresPrescription && (
          <section className={`card prescription-card prescription-card--${rx?.status.toLowerCase() ?? 'missing'}`}>
            <h3>Рецепт</h3>
            {rx ? (
              <>
                <dl className="details">
                  <dt>Номер</dt>
                  <dd>{rx.number}</dd>
                  <dt>Лікар</dt>
                  <dd>{rx.doctorName}</dd>
                  <dt>Виписано</dt>
                  <dd>{date.format(new Date(rx.issuedOn))}</dd>
                  <dt>Дійсний до</dt>
                  <dd>{date.format(new Date(rx.validUntil))}</dd>
                  <dt>Статус</dt>
                  <dd>
                    <strong>{prescriptionStatusNames[rx.status]}</strong>
                    {rx.reviewComment && <span className="muted"> ({rx.reviewComment})</span>}
                  </dd>
                </dl>
                {order.availableActions.length > 0 && (
                  <div className="staff-order__buttons">
                    {rx.status !== 'Approved' && (
                      <button
                        type="button"
                        className="button button--small"
                        disabled={busy}
                        onClick={() => run(() => staffApi.reviewPrescription(order.id, true))}
                      >
                        Рецепт дійсний
                      </button>
                    )}
                    {rx.status !== 'Rejected' && !rejecting && (
                      <button
                        type="button"
                        className="button button--small button--ghost"
                        onClick={() => setRejecting(true)}
                      >
                        Відхилити рецепт
                      </button>
                    )}
                  </div>
                )}
                {rejecting && (
                  <div className="inline-form">
                    <input
                      className="input"
                      placeholder="Причина відхилення"
                      value={rejectReason}
                      maxLength={300}
                      onChange={(e) => setRejectReason(e.target.value)}
                    />
                    <button
                      type="button"
                      className="button button--small button--danger"
                      disabled={busy || rejectReason.trim().length === 0}
                      onClick={() => run(() => staffApi.reviewPrescription(order.id, false, rejectReason.trim()))}
                    >
                      Відхилити
                    </button>
                  </div>
                )}
              </>
            ) : (
              <p className="status status--error">Рецепт не додано.</p>
            )}
          </section>
        )}

        <section className="card">
          <h3>Історія статусів</h3>
          <ol className="timeline">
            {order.history.map((h, i) => (
              <li key={i}>
                <strong>{orderStatusNames[h.to]}</strong>
                <span className="muted"> · {dateTime.format(new Date(h.changedAt))}</span>
                {h.comment && <div className="muted">{h.comment}</div>}
              </li>
            ))}
          </ol>
        </section>
      </div>
    </article>
  )
}
