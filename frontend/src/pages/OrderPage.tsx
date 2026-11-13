import { useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router'
import { ApiError } from '../api/client'
import { ordersApi } from '../api/orders'
import type { Order } from '../api/types'
import { useApi } from '../api/useApi'
import { useCart } from '../cart/useCart'
import { StatusMessage } from '../components/StatusMessage'
import { useDocumentTitle } from '../hooks/useDocumentTitle'
import { saveCheckoutPrefill } from '../orders/checkoutPrefill'
import { deliveryMethodNames, orderStatusNames, paymentMethodNames, paymentStatusNames } from '../orders/labels'
import { formatBonus, formatPrice } from '../utils/format'
import { NotFoundPage } from './NotFoundPage'

const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'long', timeStyle: 'short' })

export function OrderPage() {
  const id = Number(useParams().id)
  const placed = (useLocation().state as { placed?: boolean } | null)?.placed === true
  const loaded = useApi((signal) => ordersApi.get(id, signal), `order-${id}`)
  const [updated, setUpdated] = useState<Order | null>(null)
  const [cancelling, setCancelling] = useState(false)
  const [reason, setReason] = useState('')
  const [busy, setBusy] = useState(false)
  const [cancelError, setCancelError] = useState<string | null>(null)
  const order = updated ?? loaded.data
  useDocumentTitle(order ? `Замовлення ${order.number}` : null)
  const navigate = useNavigate()
  const { reload } = useCart()
  const [repeating, setRepeating] = useState(false)
  const { loading, error } = loaded

  if (!Number.isInteger(id) || (error instanceof ApiError && error.status === 404)) return <NotFoundPage />
  if (!order) return <StatusMessage loading={loading} error={error} />

  const { delivery } = order

  const handleRepeat = async () => {
    setRepeating(true)
    setCancelError(null)
    try {
      const result = await ordersApi.repeat(order.id)
      saveCheckoutPrefill(result.delivery)
      await reload().catch(() => undefined)
      navigate('/cart', { state: { repeatedFrom: order.number, notes: result.notes, added: result.addedItems } })
    } catch (e) {
      setCancelError(e instanceof Error ? e.message : 'Не вдалося повторити замовлення')
      setRepeating(false)
    }
  }

  const handleCancel = async () => {
    setBusy(true)
    setCancelError(null)
    try {
      setUpdated(await ordersApi.cancel(order.id, reason.trim()))
      setCancelling(false)
    } catch (e) {
      setCancelError(e instanceof Error ? e.message : 'Не вдалося скасувати замовлення')
    } finally {
      setBusy(false)
    }
  }

  return (
    <article className="order-page">
      <Link to="/account/orders">← Мої замовлення</Link>
      {placed && (
        <section className="card order-page__success">
          <h1>Дякуємо, замовлення прийнято!</h1>
          <p>
            Номер замовлення <strong>{order.number}</strong>.{' '}
            {delivery.method === 'Pickup'
              ? 'Ми повідомимо, коли воно буде готове до видачі.'
              : 'Кур’єр зателефонує перед доставкою.'}
          </p>
        </section>
      )}

      <div className="page-head">
        <h2>Замовлення {order.number}</h2>
        <span className={`order-status order-status--${order.status.toLowerCase()}`}>
          {orderStatusNames[order.status]}
        </span>
      </div>

      <div className="inline-form">
        <button type="button" className="button button--small" disabled={repeating} onClick={handleRepeat}>
          {repeating ? 'Додаємо в кошик…' : '↻ Повторити замовлення'}
        </button>
      </div>
      {order.canCancel && (
        <div className="inline-form">
          {cancelling ? (
            <>
              <input
                className="input"
                placeholder="Чому скасовуєте?"
                value={reason}
                maxLength={300}
                onChange={(e) => setReason(e.target.value)}
              />
              <button
                type="button"
                className="button button--small button--danger"
                disabled={busy || reason.trim().length < 3}
                onClick={handleCancel}
              >
                Скасувати замовлення
              </button>
              <button type="button" className="button button--small button--ghost" onClick={() => setCancelling(false)}>
                Ні
              </button>
            </>
          ) : (
            <button type="button" className="button button--small button--ghost" onClick={() => setCancelling(true)}>
              Скасувати замовлення
            </button>
          )}
        </div>
      )}
      {cancelError && <p className="status status--error">{cancelError}</p>}
      {order.cancellationReason && <p className="notice">Замовлення скасовано: {order.cancellationReason}</p>}

      <div className="order-page__grid">
        <section className="card">
          <h3>Товари</h3>
          <div className="table-wrap">
            <table className="table">
              <tbody>
                {order.items.map((i) => (
                  <tr key={i.productId}>
                    <td>
                      <Link to={`/products/${i.productId}`}>{i.name}</Link>
                    </td>
                    <td className="table__num">
                      {i.quantity} × {formatPrice(i.unitPrice)}
                    </td>
                    <td className="table__num">
                      {i.discount > 0 && <s className="muted">{formatPrice(i.unitPrice * i.quantity)}</s>}{' '}
                      {formatPrice(i.lineTotal)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <dl className="summary order-page__summary">
            <dt>Сума товарів</dt>
            <dd>{formatPrice(order.subtotal)}</dd>
            {order.discount > 0 && (
              <>
                <dt>Знижки</dt>
                <dd className="summary__discount">−{formatPrice(order.discount)}</dd>
              </>
            )}
            {order.bonusesRedeemed > 0 && (
              <>
                <dt>Бонусами</dt>
                <dd className="summary__discount">−{formatPrice(order.bonusesRedeemed)}</dd>
              </>
            )}
            <dt>Доставка</dt>
            <dd>{order.deliveryFee > 0 ? formatPrice(order.deliveryFee) : 'безкоштовно'}</dd>
            <dt className="summary__total">Разом</dt>
            <dd className="summary__total">{formatPrice(order.total)}</dd>
          </dl>
        </section>

        <section className="card">
          <h3>Отримання</h3>
          <dl className="details">
            <dt>Спосіб</dt>
            <dd>{deliveryMethodNames[delivery.method]}</dd>
            {delivery.method === 'Courier' ? (
              <>
                <dt>Адреса</dt>
                <dd>
                  {delivery.city}, {delivery.address}
                </dd>
              </>
            ) : (
              <>
                <dt>Аптека</dt>
                <dd>
                  {delivery.pharmacyName}
                  <br />
                  <span className="muted">{delivery.pharmacyAddress}</span>
                </dd>
              </>
            )}
            <dt>Отримувач</dt>
            <dd>
              {delivery.recipientName}, {delivery.recipientPhone}
            </dd>
            {order.payment && (
              <>
                <dt>Оплата</dt>
                <dd>
                  {paymentMethodNames[order.payment.method]}, {paymentStatusNames[order.payment.status]}
                </dd>
              </>
            )}
            {order.prescriptionNumber && (
              <>
                <dt>Рецепт</dt>
                <dd>№{order.prescriptionNumber}</dd>
              </>
            )}
            {order.comment && (
              <>
                <dt>Коментар</dt>
                <dd>{order.comment}</dd>
              </>
            )}
            <dt>Створено</dt>
            <dd>{dateFormat.format(new Date(order.createdAt))}</dd>
          </dl>
          {order.bonusesToAccrue > 0 && (
            <p className="muted">Після виконання буде нараховано {formatBonus(order.bonusesToAccrue)} бонусів.</p>
          )}
        </section>
      </div>
    </article>
  )
}
