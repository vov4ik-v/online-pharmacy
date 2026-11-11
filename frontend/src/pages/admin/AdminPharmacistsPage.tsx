import { useState, type FormEvent } from 'react'
import { adminApi } from '../../api/admin'
import type { AdminPharmacy, Pharmacist } from '../../api/types'
import { useApi } from '../../api/useApi'
import { fieldErrorsOf, generalErrorOf } from '../../components/forms/fieldErrors'
import { StatusMessage } from '../../components/StatusMessage'

export function AdminPharmacistsPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi((signal) => adminApi.pharmacists(signal), `admin-pharmacists-${version}`)
  const pharmacies = useApi((signal) => adminApi.pharmacies(signal), 'admin-pharmacists-pharmacies')
  const [editing, setEditing] = useState<Pharmacist | 'new' | null>(null)
  const [confirmId, setConfirmId] = useState<number | null>(null)
  const refresh = () => setVersion((v) => v + 1)

  const remove = async (id: number) => {
    await adminApi.deletePharmacist(id)
    setConfirmId(null)
    refresh()
  }

  return (
    <section>
      <div className="page-head">
        <h1>Фармацевти</h1>
        <button type="button" className="button" onClick={() => setEditing('new')}>
          + Новий фармацевт
        </button>
      </div>
      {editing && (
        <PharmacistForm
          pharmacist={editing === 'new' ? null : editing}
          pharmacies={pharmacies.data ?? []}
          onDone={() => {
            setEditing(null)
            refresh()
          }}
          onCancel={() => setEditing(null)}
        />
      )}
      <StatusMessage loading={loading && !data} error={error} empty={data?.length === 0} />
      {data && data.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Фармацевт</th>
                <th>Аптека</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.map((u) => (
                <tr key={u.id}>
                  <td>
                    <strong>{u.fullName}</strong>
                    <div className="muted">
                      {u.email}
                      {u.phone && ` · ${u.phone}`}
                    </div>
                  </td>
                  <td>{u.pharmacyName}</td>
                  <td className="table__actions">
                    <button type="button" className="button button--small button--ghost" onClick={() => setEditing(u)}>
                      Змінити
                    </button>
                    {confirmId === u.id ? (
                      <>
                        <button
                          type="button"
                          className="button button--small button--danger"
                          onClick={() => remove(u.id)}
                        >
                          Видалити
                        </button>
                        <button
                          type="button"
                          className="button button--small button--ghost"
                          onClick={() => setConfirmId(null)}
                        >
                          Ні
                        </button>
                      </>
                    ) : (
                      <button
                        type="button"
                        className="cart-line__remove"
                        aria-label="Видалити"
                        onClick={() => setConfirmId(u.id)}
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

function PharmacistForm({
  pharmacist,
  pharmacies,
  onDone,
  onCancel,
}: {
  pharmacist: Pharmacist | null
  pharmacies: AdminPharmacy[]
  onDone: () => void
  onCancel: () => void
}) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fullName, setFullName] = useState(pharmacist?.fullName ?? '')
  const [phone, setPhone] = useState(pharmacist?.phone ?? '')
  const [pharmacyId, setPharmacyId] = useState(pharmacist?.pharmacyId ?? 0)
  const [error, setError] = useState<unknown>(null)
  const errors = fieldErrorsOf(error)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      const common = { fullName: fullName.trim(), phone: phone.trim() || undefined, pharmacyId }
      if (pharmacist) await adminApi.updatePharmacist(pharmacist.id, common)
      else await adminApi.createPharmacist({ ...common, email: email.trim(), password })
      onDone()
    } catch (e) {
      setError(e)
    }
  }

  const err = (key: string) =>
    errors[key]?.length ? <span className="field__error">{errors[key].join(' ')}</span> : null

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>{pharmacist ? `Редагування: ${pharmacist.fullName}` : 'Новий фармацевт'}</h2>
      <div className="form-grid">
        {!pharmacist && (
          <>
            <label className="field">
              <span className="field__label">Email (логін)</span>
              <input className="input" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
              {err('email')}
            </label>
            <label className="field">
              <span className="field__label">Пароль</span>
              <input className="input" type="text" value={password} onChange={(e) => setPassword(e.target.value)} />
              {err('password')}
            </label>
          </>
        )}
        <label className="field">
          <span className="field__label">Ім'я та прізвище</span>
          <input className="input" value={fullName} maxLength={150} onChange={(e) => setFullName(e.target.value)} />
          {err('fullName')}
        </label>
        <label className="field">
          <span className="field__label">Телефон</span>
          <input className="input" type="tel" value={phone} maxLength={30} onChange={(e) => setPhone(e.target.value)} />
          {err('phone')}
        </label>
        <label className="field field--wide">
          <span className="field__label">Аптека</span>
          <select className="select" value={pharmacyId || ''} onChange={(e) => setPharmacyId(Number(e.target.value))}>
            <option value="">Оберіть аптеку</option>
            {pharmacies.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name}, {p.address}
              </option>
            ))}
          </select>
        </label>
      </div>
      {pharmacist && (
        <p className="form__hint">Нова аптека застосується, коли фармацевт увійде в систему наступного разу.</p>
      )}
      {generalErrorOf(error) && <p className="form__error">{generalErrorOf(error)}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={!pharmacyId || fullName.trim().length < 2}>
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
