import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import type { AdminPharmacy, SavePharmacyPayload } from '../../api/types'
import { useApi } from '../../api/useApi'
import { fieldErrorsOf, generalErrorOf } from '../../components/forms/fieldErrors'
import { StatusMessage } from '../../components/StatusMessage'

const emptyPharmacy: SavePharmacyPayload = {
  name: '',
  city: 'Львів',
  address: '',
  phone: '',
  openingHours: '08:00–21:00',
  latitude: 49.8397,
  longitude: 24.0297,
}

export function AdminPharmaciesPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi((signal) => adminApi.pharmacies(signal), `admin-pharmacies-${version}`)
  const [editing, setEditing] = useState<AdminPharmacy | 'new' | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const refresh = () => setVersion((v) => v + 1)

  const remove = async (p: AdminPharmacy) => {
    setActionError(null)
    try {
      await adminApi.deletePharmacy(p.id)
      refresh()
    } catch (e) {
      setActionError(e instanceof Error ? e.message : 'Не вдалося видалити')
    }
  }

  return (
    <section>
      <div className="page-head">
        <h1>Аптеки</h1>
        <button type="button" className="button" onClick={() => setEditing('new')}>
          + Нова аптека
        </button>
      </div>
      {actionError && <p className="status status--error">{actionError}</p>}
      {editing && (
        <PharmacyForm
          pharmacy={editing === 'new' ? null : editing}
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
                <th>Аптека</th>
                <th>Графік</th>
                <th className="table__num">Фармацевтів</th>
                <th className="table__num">Позицій</th>
                <th className="table__num">Активних замовлень</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.map((p) => (
                <tr key={p.id}>
                  <td>
                    <strong>{p.name}</strong>
                    <div className="muted">
                      {p.city}, {p.address} · {p.phone}
                    </div>
                  </td>
                  <td>{p.openingHours}</td>
                  <td className="table__num">{p.pharmacists}</td>
                  <td className="table__num">
                    <Link to={`/admin/stock?pharmacy=${p.id}`}>{p.positions}</Link>
                  </td>
                  <td className="table__num">{p.activeOrders}</td>
                  <td className="table__actions">
                    <button type="button" className="button button--small button--ghost" onClick={() => setEditing(p)}>
                      Змінити
                    </button>
                    {p.pharmacists === 0 && p.activeOrders === 0 && (
                      <button
                        type="button"
                        className="cart-line__remove"
                        aria-label="Видалити"
                        onClick={() => remove(p)}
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

function PharmacyForm({
  pharmacy,
  onDone,
  onCancel,
}: {
  pharmacy: AdminPharmacy | null
  onDone: () => void
  onCancel: () => void
}) {
  const [form, setForm] = useState<SavePharmacyPayload>(pharmacy ?? emptyPharmacy)
  const [error, setError] = useState<unknown>(null)
  const errors = fieldErrorsOf(error)
  const set = <K extends keyof SavePharmacyPayload>(key: K, value: SavePharmacyPayload[K]) =>
    setForm((f) => ({ ...f, [key]: value }))

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      if (pharmacy) await adminApi.updatePharmacy(pharmacy.id, form)
      else await adminApi.createPharmacy(form)
      onDone()
    } catch (e) {
      setError(e)
    }
  }

  const text = (key: keyof SavePharmacyPayload, label: string, maxLength: number) => (
    <label className="field">
      <span className="field__label">{label}</span>
      <input
        className={errors[key]?.length ? 'input input--error' : 'input'}
        value={form[key] as string}
        maxLength={maxLength}
        onChange={(e) => set(key, e.target.value as never)}
      />
      {errors[key]?.length ? <span className="field__error">{errors[key].join(' ')}</span> : null}
    </label>
  )
  const coord = (key: 'latitude' | 'longitude', label: string) => (
    <label className="field">
      <span className="field__label">{label}</span>
      <input
        className="input"
        type="number"
        step="0.0001"
        value={form[key]}
        onChange={(e) => set(key, Number(e.target.value))}
      />
    </label>
  )

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>{pharmacy ? `Редагування «${pharmacy.name}»` : 'Нова аптека'}</h2>
      <div className="form-grid">
        {text('name', 'Назва', 150)}
        {text('city', 'Місто', 80)}
        {text('address', 'Адреса', 250)}
        {text('phone', 'Телефон', 30)}
        {text('openingHours', 'Графік роботи', 100)}
        <div />
        {coord('latitude', 'Широта')}
        {coord('longitude', 'Довгота')}
      </div>
      <p className="form__hint">Координати потрібні для пошуку найближчої аптеки (можна скопіювати з Google Maps).</p>
      {generalErrorOf(error) && <p className="form__error">{generalErrorOf(error)}</p>}
      <div className="inline-form">
        <button type="submit" className="button">
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
