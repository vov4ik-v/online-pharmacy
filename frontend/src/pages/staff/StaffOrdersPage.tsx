import { Link, useSearchParams } from 'react-router'
import { staffApi } from '../../api/staff'
import type { OrderStatus } from '../../api/types'
import { useApi } from '../../api/useApi'
import { useAuth } from '../../auth/useAuth'
import { Pagination } from '../../components/Pagination'
import { SearchBox } from '../../components/catalog/SearchBox'
import { StatusMessage } from '../../components/StatusMessage'
import { deliveryMethodNames, orderStatusNames } from '../../orders/labels'
import { formatPrice } from '../../utils/format'

const pharmacistStatuses: OrderStatus[] = ['New', 'Reserved', 'ReadyForPickup', 'Completed', 'Cancelled']
const allStatuses = Object.keys(orderStatusNames) as OrderStatus[]
const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'short', timeStyle: 'short' })

export function StaffOrdersPage() {
  const { user } = useAuth()
  const [params, setParams] = useSearchParams()
  const status = (params.get('status') as OrderStatus | null) ?? undefined
  const search = params.get('search') ?? ''
  const page = Number(params.get('page') ?? 1)
  const statuses = user?.role === 'Admin' ? allStatuses : pharmacistStatuses

  const { data, loading, error } = useApi(
    (signal) => staffApi.orders({ status, search: search || undefined, page, pageSize: 20 }, signal),
    `staff-orders-${status}-${search}-${page}`,
  )

  const update = (changes: Record<string, string | undefined>) => {
    const next = new URLSearchParams(params)
    for (const [key, value] of Object.entries(changes)) {
      if (value) next.set(key, value)
      else next.delete(key)
    }
    if (!('page' in changes)) next.delete('page')
    setParams(next)
  }

  return (
    <section className="staff">
      <div className="page-head">
        <h1>{user?.role === 'Admin' ? 'Усі замовлення' : 'Замовлення аптеки'}</h1>
        <SearchBox
          value={search}
          placeholder="Номер, клієнт або телефон"
          onSearch={(value) => update({ search: value || undefined })}
        />
      </div>

      <div className="status-tabs" role="tablist">
        <button
          type="button"
          className={!status ? 'status-tabs__item status-tabs__item--active' : 'status-tabs__item'}
          onClick={() => update({ status: undefined })}
        >
          Усі
        </button>
        {statuses.map((s) => (
          <button
            key={s}
            type="button"
            className={status === s ? 'status-tabs__item status-tabs__item--active' : 'status-tabs__item'}
            onClick={() => update({ status: s })}
          >
            {orderStatusNames[s]}
          </button>
        ))}
      </div>

      <StatusMessage
        loading={loading && !data}
        error={error}
        empty={data?.items.length === 0}
        emptyText="Замовлень не знайдено."
      />

      {data && data.items.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Номер</th>
                <th>Створено</th>
                <th>Клієнт</th>
                <th>Отримання</th>
                <th>Статус</th>
                <th className="table__num">Сума</th>
              </tr>
            </thead>
            <tbody>
              {data.items.map((o) => (
                <tr key={o.id}>
                  <td>
                    <Link to={`/staff/orders/${o.id}`}>{o.number}</Link>
                    {o.requiresPrescription && <span className="badge badge--rx staff__rx">Rx</span>}
                  </td>
                  <td>{dateFormat.format(new Date(o.createdAt))}</td>
                  <td>{o.customerName}</td>
                  <td>{deliveryMethodNames[o.deliveryMethod]}</td>
                  <td>
                    <span className={`order-status order-status--${o.status.toLowerCase()}`}>
                      {orderStatusNames[o.status]}
                    </span>
                  </td>
                  <td className="table__num">{formatPrice(o.total)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {data && (
        <Pagination page={data.page} totalPages={data.totalPages} onChange={(p) => update({ page: String(p) })} />
      )}
    </section>
  )
}
