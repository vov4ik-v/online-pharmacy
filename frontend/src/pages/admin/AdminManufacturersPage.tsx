import { useState, type FormEvent } from 'react'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { ManufacturerListItem } from '../../api/types'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'

export function AdminManufacturersPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi(
    (signal) => catalogApi.getManufacturers(signal),
    `admin-manufacturers-${version}`,
  )
  const [editing, setEditing] = useState<ManufacturerListItem | 'new' | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const refresh = () => setVersion((v) => v + 1)

  const remove = async (m: ManufacturerListItem) => {
    setActionError(null)
    try {
      await adminApi.deleteManufacturer(m.id)
      refresh()
    } catch (e) {
      setActionError(e instanceof Error ? e.message : 'Не вдалося видалити')
    }
  }

  return (
    <section>
      <div className="page-head">
        <h1>Виробники</h1>
        <button type="button" className="button" onClick={() => setEditing('new')}>
          + Новий виробник
        </button>
      </div>
      {actionError && <p className="status status--error">{actionError}</p>}
      {editing && (
        <ManufacturerForm
          manufacturer={editing === 'new' ? null : editing}
          onDone={() => {
            setEditing(null)
            refresh()
          }}
          onCancel={() => setEditing(null)}
        />
      )}
      <StatusMessage loading={loading && !data} error={error} />
      {data && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Назва</th>
                <th>Країна</th>
                <th className="table__num">Товарів</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.map((m) => (
                <tr key={m.id}>
                  <td>{m.name}</td>
                  <td>{m.country}</td>
                  <td className="table__num">{m.productCount}</td>
                  <td className="table__actions">
                    <button type="button" className="button button--small button--ghost" onClick={() => setEditing(m)}>
                      Змінити
                    </button>
                    {m.productCount === 0 && (
                      <button
                        type="button"
                        className="cart-line__remove"
                        aria-label="Видалити"
                        onClick={() => remove(m)}
                      >
                        ✕
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}

function ManufacturerForm({
  manufacturer,
  onDone,
  onCancel,
}: {
  manufacturer: ManufacturerListItem | null
  onDone: () => void
  onCancel: () => void
}) {
  const [name, setName] = useState(manufacturer?.name ?? '')
  const [country, setCountry] = useState(manufacturer?.country ?? 'Україна')
  const [error, setError] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      const payload = { name: name.trim(), country: country.trim() }
      if (manufacturer) await adminApi.updateManufacturer(manufacturer.id, payload)
      else await adminApi.createManufacturer(payload)
      onDone()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    }
  }

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>{manufacturer ? `Редагування «${manufacturer.name}»` : 'Новий виробник'}</h2>
      <div className="form-grid">
        <label className="field">
          <span className="field__label">Назва</span>
          <input className="input" value={name} maxLength={150} onChange={(e) => setName(e.target.value)} />
        </label>
        <label className="field">
          <span className="field__label">Країна</span>
          <input className="input" value={country} maxLength={80} onChange={(e) => setCountry(e.target.value)} />
        </label>
      </div>
      {error && <p className="form__error">{error}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={name.trim().length < 2 || !country.trim()}>
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
