import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { staffApi } from '../../api/staff'
import type { PharmacyStockItem } from '../../api/types'
import { useApi } from '../../api/useApi'
import { Pagination } from '../../components/Pagination'
import { SearchBox } from '../../components/catalog/SearchBox'
import { StatusMessage } from '../../components/StatusMessage'

export function StockPage() {
  const [params, setParams] = useSearchParams()
  const search = params.get('search') ?? ''
  const lowOnly = params.get('low') === '1'
  const page = Number(params.get('page') ?? 1)
  const [edited, setEdited] = useState<Record<number, PharmacyStockItem>>({})

  const pharmacy = useApi((signal) => staffApi.myPharmacy(signal), 'my-pharmacy')
  const { data, loading, error } = useApi(
    (signal) => staffApi.stocks({ search: search || undefined, lowOnly, page, pageSize: 25 }, signal),
    `stocks-${search}-${lowOnly}-${page}`,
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
        <div>
          <h1>Залишки аптеки</h1>
          {pharmacy.data && (
            <p className="muted">
              {pharmacy.data.name}, {pharmacy.data.address}
            </p>
          )}
        </div>
        <SearchBox
          value={search}
          placeholder="Назва або діюча речовина"
          onSearch={(v) => update({ search: v || undefined })}
        />
      </div>

      <label className="checkbox stock-filter">
        <input
          type="checkbox"
          checked={lowOnly}
          onChange={(e) => update({ low: e.target.checked ? '1' : undefined })}
        />
        Лише ті, що закінчуються (5 шт. і менше)
      </label>

      <StatusMessage
        loading={loading && !data}
        error={error}
        empty={data?.items.length === 0}
        emptyText="Нічого не знайдено."
      />

      {data && data.items.length > 0 && (
        <div className="card table-wrap">
          <table className="table stock-table">
            <thead>
              <tr>
                <th>Товар</th>
                <th className="table__num">Усього</th>
                <th className="table__num">Заброньовано</th>
                <th className="table__num">Доступно</th>
                <th>Змінити кількість</th>
              </tr>
            </thead>
            <tbody>
              {data.items.map((original) => {
                const item = edited[original.productId] ?? original
                return (
                  <StockRow
                    key={item.productId}
                    item={item}
                    onSaved={(saved) => setEdited((e) => ({ ...e, [saved.productId]: saved }))}
                  />
                )
              })}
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

function StockRow({ item, onSaved }: { item: PharmacyStockItem; onSaved: (item: PharmacyStockItem) => void }) {
  const [value, setValue] = useState(String(item.quantity))
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const parsed = Number(value)
  const valid = value.trim() !== '' && Number.isInteger(parsed) && parsed >= 0
  const changed = valid && parsed !== item.quantity

  const save = async () => {
    setSaving(true)
    setError(null)
    try {
      const saved = await staffApi.setStock(item.productId, parsed)
      onSaved(saved)
      setValue(String(saved.quantity))
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    } finally {
      setSaving(false)
    }
  }

  return (
    <tr className={item.isLow ? 'stock-table__row--low' : undefined}>
      <td>
        {item.productName}
        {item.requiresPrescription && <span className="badge badge--rx staff__rx">Rx</span>}
        <div className="muted">{item.manufacturerName}</div>
      </td>
      <td className="table__num">{item.quantity}</td>
      <td className="table__num">{item.reserved}</td>
      <td className="table__num">
        <strong className={item.available === 0 ? 'amount--minus' : undefined}>{item.available}</strong>
      </td>
      <td>
        <form
          className="stock-edit"
          onSubmit={(e) => {
            e.preventDefault()
            if (changed) void save()
          }}
        >
          <input
            className="input"
            type="number"
            min={item.reserved}
            value={value}
            onChange={(e) => setValue(e.target.value)}
            aria-label={`Кількість: ${item.productName}`}
          />
          <button type="submit" className="button button--small" disabled={!changed || saving}>
            Зберегти
          </button>
        </form>
        {error && <div className="field__error">{error}</div>}
      </td>
    </tr>
  )
}
