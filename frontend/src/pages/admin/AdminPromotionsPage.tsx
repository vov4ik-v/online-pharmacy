import { useState, type FormEvent } from 'react'
import { adminApi, flattenCategories } from '../../api/admin'
import type { AdminCategory, AdminPromotion, ProductListItem } from '../../api/types'
import { useApi } from '../../api/useApi'
import { ProductPicker } from '../../components/catalog/ProductPicker'
import { StatusMessage } from '../../components/StatusMessage'

const dateTime = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'medium', timeStyle: 'short' })
const toLocalInput = (iso: string) => {
  const d = new Date(iso)
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset())
  return d.toISOString().slice(0, 16)
}
const plusDays = (days: number) => toLocalInput(new Date(Date.now() + days * 86_400_000).toISOString())

export function AdminPromotionsPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi((signal) => adminApi.promotions(signal), `admin-promotions-${version}`)
  const categories = useApi((signal) => adminApi.categories(signal), 'admin-promotions-categories')
  const [editing, setEditing] = useState<AdminPromotion | 'new' | null>(null)
  const refresh = () => setVersion((v) => v + 1)
  const categoryName = (id: number | null) => categories.data?.find((c) => c.id === id)?.name

  const status = (p: AdminPromotion) =>
    !p.isEnabled ? 'Вимкнена' : p.isActiveNow ? 'Діє' : new Date(p.startsAt) > new Date() ? 'Запланована' : 'Завершена'

  return (
    <section>
      <div className="page-head">
        <h1>Акції</h1>
        <button type="button" className="button" onClick={() => setEditing('new')}>
          + Нова акція
        </button>
      </div>
      <p className="muted">Коли акція починає діяти, всі клієнти отримують сповіщення.</p>
      {editing && (
        <PromotionForm
          promotion={editing === 'new' ? null : editing}
          categories={categories.data ?? []}
          onDone={() => {
            setEditing(null)
            refresh()
          }}
          onCancel={() => setEditing(null)}
        />
      )}
      <StatusMessage loading={loading && !data} error={error} empty={data?.length === 0} emptyText="Акцій ще немає." />
      {data && data.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Акція</th>
                <th>Діє на</th>
                <th>Період</th>
                <th>Статус</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.map((p) => (
                <tr key={p.id}>
                  <td>
                    <strong>
                      −{p.discountPercent}% · {p.title}
                    </strong>
                    {p.description && <div className="muted">{p.description}</div>}
                  </td>
                  <td>
                    {p.productId
                      ? `Товар #${p.productId}`
                      : p.categoryId
                        ? `Категорія «${categoryName(p.categoryId) ?? p.categoryId}»`
                        : 'Усі товари'}
                  </td>
                  <td className="muted">
                    {dateTime.format(new Date(p.startsAt))} — {dateTime.format(new Date(p.endsAt))}
                  </td>
                  <td>
                    <span className={p.isActiveNow ? 'order-status order-status--completed' : 'order-status'}>
                      {status(p)}
                    </span>
                  </td>
                  <td className="table__actions">
                    <button
                      type="button"
                      className="button button--small button--ghost"
                      onClick={() => adminApi.setPromotionEnabled(p.id, !p.isEnabled).then(refresh)}
                    >
                      {p.isEnabled ? 'Вимкнути' : 'Увімкнути'}
                    </button>
                    <button type="button" className="button button--small button--ghost" onClick={() => setEditing(p)}>
                      Змінити
                    </button>
                    <button
                      type="button"
                      className="cart-line__remove"
                      aria-label="Видалити"
                      onClick={() => adminApi.deletePromotion(p.id).then(refresh)}
                    >
                      ✕
                    </button>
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

type Target = 'all' | 'product' | 'category'

function PromotionForm({
  promotion,
  categories,
  onDone,
  onCancel,
}: {
  promotion: AdminPromotion | null
  categories: AdminCategory[]
  onDone: () => void
  onCancel: () => void
}) {
  const [title, setTitle] = useState(promotion?.title ?? '')
  const [description, setDescription] = useState(promotion?.description ?? '')
  const [percent, setPercent] = useState(promotion?.discountPercent ?? 10)
  const [target, setTarget] = useState<Target>(
    promotion?.productId ? 'product' : promotion?.categoryId ? 'category' : 'all',
  )
  const [product, setProduct] = useState<ProductListItem | null>(
    promotion?.productId
      ? ({ id: promotion.productId, name: `Товар #${promotion.productId}` } as ProductListItem)
      : null,
  )
  const [categoryId, setCategoryId] = useState<number>(promotion?.categoryId ?? 0)
  const [startsAt, setStartsAt] = useState(promotion ? toLocalInput(promotion.startsAt) : plusDays(0))
  const [endsAt, setEndsAt] = useState(promotion ? toLocalInput(promotion.endsAt) : plusDays(14))
  const [error, setError] = useState<string | null>(null)

  const valid =
    title.trim().length >= 3 &&
    percent >= 1 &&
    percent <= 90 &&
    (target !== 'product' || product !== null) &&
    (target !== 'category' || categoryId > 0)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    const payload = {
      title: title.trim(),
      description: description.trim() || null,
      discountPercent: percent,
      productId: target === 'product' ? (product?.id ?? null) : null,
      categoryId: target === 'category' ? categoryId : null,
      startsAt: new Date(startsAt).toISOString(),
      endsAt: new Date(endsAt).toISOString(),
    }
    try {
      if (promotion) await adminApi.updatePromotion(promotion.id, payload)
      else await adminApi.createPromotion(payload)
      onDone()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    }
  }

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>{promotion ? `Редагування «${promotion.title}»` : 'Нова акція'}</h2>
      <div className="form-grid">
        <label className="field">
          <span className="field__label">Назва</span>
          <input className="input" value={title} maxLength={150} onChange={(e) => setTitle(e.target.value)} />
        </label>
        <label className="field">
          <span className="field__label">Знижка, %</span>
          <input
            className="input"
            type="number"
            min={1}
            max={90}
            value={percent}
            onChange={(e) => setPercent(Number(e.target.value))}
          />
        </label>
        <label className="field field--wide">
          <span className="field__label">Опис для клієнтів</span>
          <input
            className="input"
            value={description}
            maxLength={500}
            onChange={(e) => setDescription(e.target.value)}
          />
        </label>
        <label className="field">
          <span className="field__label">Діє на</span>
          <select className="select" value={target} onChange={(e) => setTarget(e.target.value as Target)}>
            <option value="all">Усі товари</option>
            <option value="category">Категорію (з підкатегоріями)</option>
            <option value="product">Окремий товар</option>
          </select>
        </label>
        <div className="field">
          {target === 'category' && (
            <>
              <span className="field__label">Категорія</span>
              <select
                className="select"
                value={categoryId || ''}
                onChange={(e) => setCategoryId(Number(e.target.value))}
              >
                <option value="">Оберіть категорію</option>
                {flattenCategories(categories).map(({ category, depth }) => (
                  <option key={category.id} value={category.id}>
                    {'— '.repeat(depth)}
                    {category.name}
                  </option>
                ))}
              </select>
            </>
          )}
          {target === 'product' && (
            <>
              <span className="field__label">Товар</span>
              <ProductPicker value={product} onChange={setProduct} />
            </>
          )}
        </div>
        <label className="field">
          <span className="field__label">Початок</span>
          <input
            className="input"
            type="datetime-local"
            value={startsAt}
            onChange={(e) => setStartsAt(e.target.value)}
          />
        </label>
        <label className="field">
          <span className="field__label">Завершення</span>
          <input className="input" type="datetime-local" value={endsAt} onChange={(e) => setEndsAt(e.target.value)} />
        </label>
      </div>
      {error && <p className="form__error">{error}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={!valid}>
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
