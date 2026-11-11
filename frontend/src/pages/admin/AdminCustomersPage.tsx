import { useState, type FormEvent } from 'react'
import { adminApi } from '../../api/admin'
import { loyaltyApi } from '../../api/loyalty'
import type { AdminCustomer, CustomerCategory } from '../../api/types'
import { useApi } from '../../api/useApi'
import { SearchBox } from '../../components/catalog/SearchBox'
import { Pagination } from '../../components/Pagination'
import { StatusMessage } from '../../components/StatusMessage'
import { formatBonus, formatPrice } from '../../utils/format'

const categoryNames: Record<CustomerCategory, string> = {
  Regular: 'Звичайний',
  Social: 'Соціальний',
  Premium: 'Преміум',
}

export function AdminCustomersPage() {
  const [search, setSearch] = useState('')
  const [category, setCategory] = useState<CustomerCategory | ''>('')
  const [page, setPage] = useState(1)
  const [version, setVersion] = useState(0)
  const [adjusting, setAdjusting] = useState<AdminCustomer | null>(null)
  const rules = useApi((signal) => loyaltyApi.categories(signal), 'admin-loyalty-rules')
  const { data, loading, error } = useApi(
    (signal) => adminApi.customers({ search: search || undefined, category: category || undefined, page }, signal),
    `admin-customers-${search}-${category}-${page}-${version}`,
  )
  const refresh = () => setVersion((v) => v + 1)

  return (
    <section>
      <h1>Клієнти та лояльність</h1>

      {rules.data && (
        <div className="card table-wrap loyalty-rules">
          <h2>Правила категорій</h2>
          <table className="table">
            <thead>
              <tr>
                <th>Категорія</th>
                <th>Знижка</th>
                <th className="table__num">Бонуси</th>
                <th className="table__num">Оплата бонусами</th>
                <th>Доставка</th>
              </tr>
            </thead>
            <tbody>
              {rules.data.map((r) => (
                <tr key={r.category}>
                  <td>
                    <strong>{r.categoryName}</strong>
                  </td>
                  <td>{r.discountDescription}</td>
                  <td className="table__num">{Math.round(r.bonusAccrualRate * 100)}%</td>
                  <td className="table__num">до {Math.round(r.maxRedeemShare * 100)}%</td>
                  <td>
                    {r.courierFee === 0
                      ? 'безкоштовно'
                      : `${formatPrice(r.courierFee)}, від ${formatPrice(r.freeDeliveryFrom ?? 0)} — безкоштовно`}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <p className="form__hint">
            Правила кожної категорії задає окрема фабрика політик (патерн Abstract Factory) у коді. Тут адміністратор
            призначає клієнтам категорію і коригує баланс бонусів.
          </p>
        </div>
      )}

      <div className="stock-toolbar">
        <SearchBox
          value={search}
          placeholder="Ім'я, email або телефон"
          onSearch={(v) => {
            setSearch(v)
            setPage(1)
          }}
        />
        <select
          className="select"
          value={category}
          aria-label="Категорія"
          onChange={(e) => {
            setCategory(e.target.value as CustomerCategory | '')
            setPage(1)
          }}
        >
          <option value="">Усі категорії</option>
          {Object.entries(categoryNames).map(([value, name]) => (
            <option key={value} value={value}>
              {name}
            </option>
          ))}
        </select>
      </div>

      {adjusting && (
        <BonusForm
          customer={adjusting}
          onDone={() => {
            setAdjusting(null)
            refresh()
          }}
          onCancel={() => setAdjusting(null)}
        />
      )}

      <StatusMessage
        loading={loading && !data}
        error={error}
        empty={data?.items.length === 0}
        emptyText="Клієнтів не знайдено."
      />
      {data && data.items.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Клієнт</th>
                <th>Категорія</th>
                <th className="table__num">Бонуси</th>
                <th className="table__num">Замовлень</th>
                <th className="table__num">Сума покупок</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.items.map((c) => (
                <tr key={c.id}>
                  <td>
                    <strong>{c.fullName}</strong>
                    <div className="muted">
                      {c.email}
                      {c.cardNumber && ` · картка ${c.cardNumber}`}
                    </div>
                  </td>
                  <td>
                    {c.category && (
                      <select
                        className="select select--compact"
                        value={c.category}
                        aria-label={`Категорія клієнта ${c.fullName}`}
                        onChange={(e) =>
                          adminApi.setCustomerCategory(c.id, e.target.value as CustomerCategory).then(refresh)
                        }
                      >
                        {Object.entries(categoryNames).map(([value, name]) => (
                          <option key={value} value={value}>
                            {name}
                          </option>
                        ))}
                      </select>
                    )}
                  </td>
                  <td className="table__num">{formatBonus(c.bonusBalance)}</td>
                  <td className="table__num">{c.ordersCount}</td>
                  <td className="table__num">{formatPrice(c.ordersTotal)}</td>
                  <td className="table__actions">
                    {c.category && (
                      <button
                        type="button"
                        className="button button--small button--ghost"
                        onClick={() => setAdjusting(c)}
                      >
                        ± Бонуси
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {data && <Pagination page={data.page} totalPages={data.totalPages} onChange={setPage} />}
    </section>
  )
}

function BonusForm({
  customer,
  onDone,
  onCancel,
}: {
  customer: AdminCustomer
  onDone: () => void
  onCancel: () => void
}) {
  const [amount, setAmount] = useState(0)
  const [reason, setReason] = useState('')
  const [error, setError] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      await adminApi.adjustBonuses(customer.id, amount, reason.trim())
      onDone()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося змінити баланс')
    }
  }

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>
        Бонуси: {customer.fullName} (зараз {formatBonus(customer.bonusBalance)})
      </h2>
      <div className="form-grid">
        <label className="field">
          <span className="field__label">Кількість (від'ємна — списати)</span>
          <input
            className="input"
            type="number"
            step="0.01"
            value={amount}
            onChange={(e) => setAmount(Number(e.target.value))}
          />
        </label>
        <label className="field">
          <span className="field__label">Причина</span>
          <input className="input" value={reason} maxLength={150} onChange={(e) => setReason(e.target.value)} />
        </label>
      </div>
      {error && <p className="form__error">{error}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={amount === 0 || reason.trim().length < 3}>
          Застосувати
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
