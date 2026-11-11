import { Link } from 'react-router'
import { ordersApi } from '../../api/orders'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'
import { deliveryMethodNames, orderStatusNames } from '../../orders/labels'
import { formatPrice } from '../../utils/format'

const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium', timeStyle: 'short' })

export function MyOrdersPage() {
  const { data, loading, error } = useApi((signal) => ordersApi.list(signal), 'my-orders')

  return (
    <section>
      <h1>Мої замовлення</h1>
      <StatusMessage loading={loading} error={error} empty={data?.length === 0} emptyText="Замовлень ще немає." />
      {data && data.length === 0 && (
        <Link to="/catalog" className="button">
          Перейти до каталогу
        </Link>
      )}
      {data && data.length > 0 && (
        <ul className="my-orders">
          {data.map((o) => (
            <li key={o.id}>
              <Link to={`/orders/${o.id}`} className="card my-orders__item">
                <div>
                  <strong>{o.number}</strong>
                  <div className="muted">
                    {dateFormat.format(new Date(o.createdAt))} · {deliveryMethodNames[o.deliveryMethod]} ·{' '}
                    {o.itemsCount} шт.
                  </div>
                </div>
                <span className={`order-status order-status--${o.status.toLowerCase()}`}>
                  {orderStatusNames[o.status]}
                </span>
                <strong className="my-orders__total">{formatPrice(o.total)}</strong>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
