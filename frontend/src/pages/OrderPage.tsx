import { Link, useLocation, useParams } from 'react-router'
import { ApiError } from '../api/client'
import { ordersApi } from '../api/orders'
import { useApi } from '../api/useApi'
import { StatusMessage } from '../components/StatusMessage'
import { deliveryMethodNames, orderStatusNames, paymentMethodNames, paymentStatusNames } from '../orders/labels'
import { formatBonus, formatPrice } from '../utils/format'
import { NotFoundPage } from './NotFoundPage'

const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'long', timeStyle: 'short' })

export function OrderPage() {
  const id = Number(useParams().id)
  const placed = (useLocation().state as { placed?: boolean } | null)?.placed === true
  const { data: order, loading, error } = useApi((signal) => ordersApi.get(id, signal), `order-${id}`)

  if (!Number.isInteger(id) || (error instanceof ApiError && error.status === 404)) return <NotFoundPage />
  if (!order) return <StatusMessage loading={loading} error={error} />

  const { delivery } = order

  return (
    <article className="order-page">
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

      <div className="order-page__grid">
        <section className="card">
          <h3>Товари</h3>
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
