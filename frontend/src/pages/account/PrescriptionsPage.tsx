import { useState, type FormEvent } from 'react'
import { prescriptionsApi } from '../../api/prescriptions'
import type { SavedPrescription } from '../../api/types'
import { useApi } from '../../api/useApi'
import { FormField } from '../../components/forms/FormField'
import { fieldErrorsOf, generalErrorOf } from '../../components/forms/fieldErrors'
import { StatusMessage } from '../../components/StatusMessage'
import { prescriptionStatusNames } from '../../orders/labels'

const date = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium' })
const today = () => new Date().toISOString().slice(0, 10)
const inDays = (days: number) => {
  const d = new Date()
  d.setDate(d.getDate() + days)
  return d.toISOString().slice(0, 10)
}

export function PrescriptionsPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi((signal) => prescriptionsApi.mine(signal), `prescriptions-${version}`)
  const [adding, setAdding] = useState(false)

  return (
    <section>
      <div className="page-head">
        <h1>Мої рецепти</h1>
        {!adding && (
          <button type="button" className="button button--small" onClick={() => setAdding(true)}>
            + Додати рецепт
          </button>
        )}
      </div>
      <p className="muted">
        Збережені рецепти можна обрати під час оформлення замовлення з рецептурними препаратами. Фармацевт перевіряє
        рецепт перед підтвердженням замовлення.
      </p>

      {adding && (
        <PrescriptionForm
          onCancel={() => setAdding(false)}
          onSaved={() => {
            setAdding(false)
            setVersion((v) => v + 1)
          }}
        />
      )}

      <StatusMessage
        loading={loading && !data}
        error={error}
        empty={data?.length === 0}
        emptyText="Рецептів ще немає."
      />
      {data && data.length > 0 && (
        <ul className="prescription-list">
          {data.map((p) => (
            <PrescriptionItem key={p.id} prescription={p} onDeleted={() => setVersion((v) => v + 1)} />
          ))}
        </ul>
      )}
    </section>
  )
}

function PrescriptionItem({ prescription: p, onDeleted }: { prescription: SavedPrescription; onDeleted: () => void }) {
  const [error, setError] = useState<string | null>(null)
  const [confirm, setConfirm] = useState(false)

  const remove = async () => {
    setError(null)
    try {
      await prescriptionsApi.remove(p.id)
      onDeleted()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося видалити')
      setConfirm(false)
    }
  }

  const state = p.status === 'Rejected' ? 'rejected' : p.isValidToday ? 'valid' : 'expired'

  return (
    <li className={`card prescription-item prescription-item--${state}`}>
      <div>
        <strong>Рецепт №{p.number}</strong>
        <div className="muted">
          {p.doctorName} · виписано {date.format(new Date(p.issuedOn))} · дійсний до{' '}
          {date.format(new Date(p.validUntil))}
        </div>
        {p.note && <div>{p.note}</div>}
        <div className="prescription-item__status">
          {state === 'expired' ? 'Термін дії минув' : `Статус: ${prescriptionStatusNames[p.status]}`}
          {p.reviewComment && ` (${p.reviewComment})`}
          {p.isUsed && ' · використано в замовленні'}
        </div>
        {error && <p className="field__error">{error}</p>}
      </div>
      {!p.isUsed &&
        (confirm ? (
          <div className="inline-form">
            <button type="button" className="button button--small button--danger" onClick={remove}>
              Видалити
            </button>
            <button type="button" className="button button--small button--ghost" onClick={() => setConfirm(false)}>
              Ні
            </button>
          </div>
        ) : (
          <button
            type="button"
            className="cart-line__remove"
            aria-label="Видалити рецепт"
            onClick={() => setConfirm(true)}
          >
            ✕
          </button>
        ))}
    </li>
  )
}

function PrescriptionForm({ onCancel, onSaved }: { onCancel: () => void; onSaved: () => void }) {
  const [number, setNumber] = useState('')
  const [doctorName, setDoctorName] = useState('')
  const [issuedOn, setIssuedOn] = useState(today())
  const [validUntil, setValidUntil] = useState(inDays(30))
  const [note, setNote] = useState('')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<unknown>(null)
  const errors = fieldErrorsOf(error)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      await prescriptionsApi.create({ number, doctorName, issuedOn, validUntil, note: note.trim() || undefined })
      onSaved()
    } catch (e) {
      setError(e)
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="card form prescription-form" onSubmit={submit} noValidate>
      <div className="form-grid">
        <FormField
          label="Номер рецепта"
          name="number"
          value={number}
          onChange={(e) => setNumber(e.target.value)}
          errors={errors.number}
          maxLength={50}
        />
        <FormField
          label="Лікар"
          name="doctorName"
          value={doctorName}
          onChange={(e) => setDoctorName(e.target.value)}
          errors={errors.doctorName}
          placeholder="Прізвище та ініціали"
          maxLength={150}
        />
        <FormField
          label="Дата виписки"
          name="issuedOn"
          type="date"
          value={issuedOn}
          onChange={(e) => setIssuedOn(e.target.value)}
          errors={errors.issuedOn}
        />
        <FormField
          label="Дійсний до"
          name="validUntil"
          type="date"
          value={validUntil}
          onChange={(e) => setValidUntil(e.target.value)}
          errors={errors.validUntil}
        />
      </div>
      <FormField label="Примітка" name="note" value={note} onChange={(e) => setNote(e.target.value)} maxLength={500} />
      {generalErrorOf(error) && <p className="form__error">{generalErrorOf(error)}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={saving || !number.trim() || !doctorName.trim()}>
          Зберегти рецепт
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
