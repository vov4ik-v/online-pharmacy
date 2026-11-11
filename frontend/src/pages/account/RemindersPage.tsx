import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { subscriptionsApi } from '../../api/notifications'
import { remindersApi } from '../../api/reminders'
import type { MedicationReminder, ProductListItem } from '../../api/types'
import { useApi } from '../../api/useApi'
import { ProductPicker } from '../../components/catalog/ProductPicker'
import { StatusMessage } from '../../components/StatusMessage'

const dateTime = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium', timeStyle: 'short' })
const toLocalInput = (iso: string) => {
  const d = new Date(iso)
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset())
  return d.toISOString().slice(0, 16)
}
const tomorrowMorning = () => {
  const d = new Date()
  d.setDate(d.getDate() + 1)
  d.setHours(9, 0, 0, 0)
  return toLocalInput(d.toISOString())
}

export function RemindersPage() {
  const [version, setVersion] = useState(0)
  const reminders = useApi((signal) => remindersApi.mine(signal), `reminders-${version}`)
  const subscriptions = useApi((signal) => subscriptionsApi.mine(signal), `subscriptions-${version}`)
  const [editing, setEditing] = useState<MedicationReminder | 'new' | null>(null)
  const refresh = () => setVersion((v) => v + 1)

  return (
    <section className="reminders-page">
      <div className="page-head">
        <h1>Нагадування</h1>
        {editing === null && (
          <button type="button" className="button button--small" onClick={() => setEditing('new')}>
            + Нове нагадування
          </button>
        )}
      </div>
      <p className="muted">
        Нагадаємо поповнити запас препаратів, які ви приймаєте регулярно. Сповіщення приходить у розділ сповіщень і на
        email.
      </p>

      {editing !== null && (
        <ReminderForm
          reminder={editing === 'new' ? null : editing}
          onCancel={() => setEditing(null)}
          onSaved={() => {
            setEditing(null)
            refresh()
          }}
        />
      )}

      <StatusMessage
        loading={reminders.loading && !reminders.data}
        error={reminders.error}
        empty={reminders.data?.length === 0}
        emptyText="Нагадувань ще немає."
      />
      {reminders.data && reminders.data.length > 0 && (
        <ul className="reminder-list">
          {reminders.data.map((r) => (
            <ReminderItem key={r.id} reminder={r} onEdit={() => setEditing(r)} onChanged={refresh} />
          ))}
        </ul>
      )}

      <h2>Очікую наявності</h2>
      <StatusMessage
        loading={subscriptions.loading && !subscriptions.data}
        error={subscriptions.error}
        empty={subscriptions.data?.length === 0}
        emptyText="Немає активних підписок. Натисніть «Повідомити, коли з’явиться» на сторінці товару, якого немає в наявності."
      />
      {subscriptions.data && subscriptions.data.length > 0 && (
        <ul className="reminder-list">
          {subscriptions.data.map((s) => (
            <li key={s.id} className="card reminder-item">
              <div>
                <Link to={`/products/${s.productId}`}>{s.productName}</Link>
                <div className="muted">{s.pharmacyName ?? 'Будь-яка аптека мережі'}</div>
              </div>
              <button
                type="button"
                className="button button--small button--ghost"
                onClick={() => subscriptionsApi.unsubscribe(s.id).then(refresh)}
              >
                Відписатися
              </button>
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}

function ReminderItem({
  reminder: r,
  onEdit,
  onChanged,
}: {
  reminder: MedicationReminder
  onEdit: () => void
  onChanged: () => void
}) {
  const [busy, setBusy] = useState(false)
  const run = async (action: () => Promise<unknown>) => {
    setBusy(true)
    try {
      await action()
      onChanged()
    } finally {
      setBusy(false)
    }
  }

  return (
    <li className={r.isActive ? 'card reminder-item' : 'card reminder-item reminder-item--paused'}>
      <div>
        <Link to={`/products/${r.productId}`}>{r.productName}</Link>
        <div className="muted">
          Кожні {r.intervalDays} дн. · наступне: {r.isActive ? dateTime.format(new Date(r.nextRemindAt)) : 'на паузі'}
        </div>
        {r.note && <div>{r.note}</div>}
      </div>
      <div className="inline-form">
        <button type="button" className="button button--small button--ghost" disabled={busy} onClick={onEdit}>
          Змінити
        </button>
        <button
          type="button"
          className="button button--small button--ghost"
          disabled={busy}
          onClick={() => run(() => remindersApi.setActive(r.id, !r.isActive))}
        >
          {r.isActive ? 'Пауза' : 'Відновити'}
        </button>
        <button
          type="button"
          className="cart-line__remove"
          aria-label="Видалити нагадування"
          disabled={busy}
          onClick={() => run(() => remindersApi.remove(r.id))}
        >
          ✕
        </button>
      </div>
    </li>
  )
}

function ReminderForm({
  reminder,
  onCancel,
  onSaved,
}: {
  reminder: MedicationReminder | null
  onCancel: () => void
  onSaved: () => void
}) {
  const [product, setProduct] = useState<ProductListItem | null>(
    reminder ? ({ id: reminder.productId, name: reminder.productName } as ProductListItem) : null,
  )
  const [intervalDays, setIntervalDays] = useState(reminder?.intervalDays ?? 30)
  const [next, setNext] = useState(reminder ? toLocalInput(reminder.nextRemindAt) : tomorrowMorning())
  const [note, setNote] = useState(reminder?.note ?? '')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    if (!product) return
    setSaving(true)
    setError(null)
    const payload = {
      productId: product.id,
      intervalDays,
      nextRemindAt: new Date(next).toISOString(),
      note: note.trim() || undefined,
    }
    try {
      if (reminder) await remindersApi.update(reminder.id, payload)
      else await remindersApi.create(payload)
      onSaved()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="card form reminder-form" onSubmit={submit} noValidate>
      <div className="field">
        <span className="field__label">Препарат</span>
        {reminder ? <strong>{reminder.productName}</strong> : <ProductPicker value={product} onChange={setProduct} />}
      </div>
      <div className="form-grid">
        <label className="field">
          <span className="field__label">Нагадувати кожні (днів)</span>
          <input
            className="input"
            type="number"
            min={1}
            max={180}
            value={intervalDays}
            onChange={(e) => setIntervalDays(Number(e.target.value))}
          />
        </label>
        <label className="field">
          <span className="field__label">Перше нагадування</span>
          <input className="input" type="datetime-local" value={next} onChange={(e) => setNext(e.target.value)} />
        </label>
      </div>
      <label className="field">
        <span className="field__label">Примітка</span>
        <input
          className="input"
          value={note}
          maxLength={300}
          placeholder="Наприклад: 1 таблетка зранку"
          onChange={(e) => setNote(e.target.value)}
        />
      </label>
      {error && <p className="form__error">{error}</p>}
      <div className="inline-form">
        <button
          type="submit"
          className="button"
          disabled={saving || !product || intervalDays < 1 || intervalDays > 180 || !next}
        >
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
