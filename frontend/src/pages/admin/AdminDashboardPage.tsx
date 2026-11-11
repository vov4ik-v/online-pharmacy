import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'
import { orderStatusNames } from '../../orders/labels'
import { formatPrice } from '../../utils/format'

export function AdminDashboardPage() {
  const { data, loading, error } = useApi((signal) => adminApi.dashboard(signal), 'admin-dashboard')

  if (!data) return <StatusMessage loading={loading} error={error} />

  const tiles = [
    { label: 'Замовлень сьогодні', value: String(data.ordersToday), to: '/staff/orders' },
    { label: 'Виручка сьогодні', value: formatPrice(data.revenueToday) },
    { label: 'Виручка за місяць', value: formatPrice(data.revenueMonth) },
    {
      label: 'Рецепти на перевірці',
      value: String(data.pendingPrescriptions),
      warn: data.pendingPrescriptions > 0,
      to: '/staff/orders?rx=1',
    },
    {
      label: 'Позицій закінчується',
      value: String(data.lowStockPositions),
      warn: data.lowStockPositions > 0,
      to: '/admin/stock?low=1',
    },
    { label: 'Активних акцій', value: String(data.activePromotions), to: '/admin/promotions' },
    { label: 'Товарів у каталозі', value: String(data.products), to: '/admin/products' },
    { label: 'Аптек', value: String(data.pharmacies), to: '/admin/pharmacies' },
    { label: 'Клієнтів', value: String(data.customers), to: '/admin/customers' },
    { label: 'Фармацевтів', value: String(data.pharmacists), to: '/admin/pharmacists' },
  ]
  const totalOrders = data.ordersByStatus.reduce((sum, s) => sum + s.count, 0)

  return (
    <section>
      <h1>Огляд</h1>
      <div className="stat-grid">
        {tiles.map((t) => {
          const body = (
            <>
              <span className="stat__value">{t.value}</span>
              <span className="stat__label">{t.label}</span>
            </>
          )
          const className = t.warn ? 'card stat stat--warn' : 'card stat'
          return t.to ? (
            <Link key={t.label} to={t.to} className={className}>
              {body}
            </Link>
          ) : (
            <div key={t.label} className={className}>
              {body}
            </div>
          )
        })}
      </div>

      <section className="card admin-status">
        <h2>Замовлення за статусами</h2>
        {data.ordersByStatus.length === 0 ? (
          <p className="muted">Замовлень ще немає.</p>
        ) : (
          <ul className="status-bars">
            {data.ordersByStatus.map((s) => (
              <li key={s.status}>
                <Link to={`/staff/orders?status=${s.status}`} className="status-bars__label">
                  {orderStatusNames[s.status]}
                </Link>
                <span className="status-bars__track">
                  <span className="status-bars__fill" style={{ width: `${(s.count / totalOrders) * 100}%` }} />
                </span>
                <span className="status-bars__count">{s.count}</span>
              </li>
            ))}
          </ul>
        )}
      </section>
    </section>
  )
}
