import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { staffApi } from '../../api/staff'
import type { DeliveryMethod, OrderStatus } from '../../api/types'
import { useApi } from '../../api/useApi'
import { useAuth } from '../../auth/useAuth'
import { Pagination } from '../../components/Pagination'
import { SearchBox } from '../../components/catalog/SearchBox'
import { StatusMessage } from '../../components/StatusMessage'
import { deliveryMethodNames, orderStatusNames, prescriptionStatusNames } from '../../orders/labels'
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
  const rxOnly = params.get('rx') === '1'
  const deliveryMethod = (params.get('delivery') as DeliveryMethod | null) ?? undefined
  const pharmacyId = params.get('pharmacy') ? Number(params.get('pharmacy')) : undefined
  const isAdmin = user?.role === 'Admin'
  const statuses = isAdmin ? allStatuses : pharmacistStatuses

  const pharmacies = useApi(
    (signal) => (isAdmin ? adminApi.pharmacies(signal) : Promise.resolve([])),
    `staff-orders-pharmacies-${isAdmin}`,
  )
  const { data, loading, error } = useApi(
    (signal) =>
      staffApi.orders(
        {
          status,
          search: search || undefined,
          prescriptionPending: rxOnly || undefined,
          deliveryMethod,
          pharmacyId,
          page,
          pageSize: 20,
        },
        signal,
      ),
    `staff-orders-${status}-${search}-${rxOnly}-${deliveryMethod}-${pharmacyId}-${page}`,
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
          className={!status && !rxOnly ? 'status-tabs__item status-tabs__item--active' : 'status-tabs__item'}
          onClick={() => update({ status: undefined, rx: undefined })}
        >
          Усі
        </button>
        <button
          type="button"
          className={
            rxOnly
              ? 'status-tabs__item status-tabs__item--active status-tabs__item--rx'
              : 'status-tabs__item status-tabs__item--rx'
          }
          onClick={() => update({ status: undefined, rx: '1' })}
        >
          Рецепт на перевірці
        </button>
        {statuses.map((s) => (
          <button
            key={s}
            type="button"
            className={status === s ? 'status-tabs__item status-tabs__item--active' : 'status-tabs__item'}
            onClick={() => update({ status: s, rx: undefined })}
          >
            {orderStatusNames[s]}
          </button>
        ))}
      </div>

      {isAdmin && (
        <div className="stock-toolbar">
          <select
            className="select"
            aria-label="Спосіб отримання"
            value={deliveryMethod ?? ''}
            onChange={(e) => update({ delivery: e.target.value || undefined })}
          >
            <option value="">Будь-який спосіб отримання</option>
            <option value="Courier">{deliveryMethodNames.Courier}</option>
            <option value="Pickup">{deliveryMethodNames.Pickup}</option>
          </select>
          <select
            className="select"
            aria-label="Аптека"
            value={pharmacyId ?? ''}
            onChange={(e) => update({ pharmacy: e.target.value || undefined })}
          >
            <option value="">Усі аптеки</option>
            {(pharmacies.data ?? []).map((p) => (
              <option key={p.id} value={p.id}>
                {p.name}
              </option>
            ))}
          </select>
        </div>
      )}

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
                  <td className="table__nowrap">
                    <Link to={`/staff/orders/${o.id}`}>{o.number}</Link>
                    {o.requiresPrescription && (
                      <span
                        className="badge badge--rx staff__rx"
                        title={
                          o.prescriptionStatus
                            ? `Рецепт: ${prescriptionStatusNames[o.prescriptionStatus]}`
                            : 'Рецепт не додано'
                        }
                      >
                        Rx{o.prescriptionStatus === 'Pending' ? ' ⏳' : o.prescriptionStatus === 'Approved' ? ' ✓' : ''}
                      </span>
                    )}
                  </td>
                  <td>{dateFormat.format(new Date(o.createdAt))}</td>
                  <td>{o.customerName}</td>
                  <td>
                    {deliveryMethodNames[o.deliveryMethod]}
                    {isAdmin && o.pharmacyName && <div className="muted">{o.pharmacyName}</div>}
                  </td>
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
