import { useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { adminApi, flattenCategories } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { AdminProduct, ProductType, SaveProductPayload } from '../../api/types'
import { useApi } from '../../api/useApi'
import { fieldErrorsOf, generalErrorOf } from '../../components/forms/fieldErrors'
import { StatusMessage } from '../../components/StatusMessage'

const empty: SaveProductPayload = {
  type: 'Medicine',
  name: '',
  description: '',
  price: 0,
  imageUrl: null,
  categoryId: 0,
  manufacturerId: 0,
  isSocial: false,
  requiresPrescription: false,
  activeIngredient: '',
  dosageForm: '',
  strength: '',
  composition: '',
  purpose: '',
  warrantyMonths: null,
}

export function AdminProductFormPage() {
  const id = useParams().id
  const isNew = id === undefined
  const product = useApi(
    (signal) => (isNew ? Promise.resolve(null) : adminApi.product(Number(id), signal)),
    `admin-product-${id ?? 'new'}`,
  )

  if (!isNew && !product.data) return <StatusMessage loading={product.loading} error={product.error} />
  return <ProductForm key={id ?? 'new'} initial={product.data ?? null} />
}

function ProductForm({ initial }: { initial: AdminProduct | null }) {
  const navigate = useNavigate()
  const categories = useApi((signal) => adminApi.categories(signal), 'admin-categories-form')
  const manufacturers = useApi((signal) => catalogApi.getManufacturers(signal), 'admin-manufacturers-form')
  const [form, setForm] = useState<SaveProductPayload>(initial ?? empty)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<unknown>(null)
  const errors = fieldErrorsOf(error)

  const set = <K extends keyof SaveProductPayload>(key: K, value: SaveProductPayload[K]) =>
    setForm((f) => ({ ...f, [key]: value }))

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setError(null)
    try {
      const payload = { ...form, imageUrl: form.imageUrl?.trim() || null }
      const saved = initial ? await adminApi.updateProduct(initial.id, payload) : await adminApi.createProduct(payload)
      navigate(`/admin/products?search=${encodeURIComponent(saved.name)}`)
    } catch (e) {
      setError(e)
    } finally {
      setSaving(false)
    }
  }

  const field = (key: keyof SaveProductPayload, label: string, props: Record<string, unknown> = {}) => (
    <label className="field">
      <span className="field__label">{label}</span>
      <input
        className={errors[key]?.length ? 'input input--error' : 'input'}
        value={(form[key] as string | number | null) ?? ''}
        onChange={(e) =>
          set(
            key,
            (props.type === 'number'
              ? e.target.value === ''
                ? null
                : Number(e.target.value)
              : e.target.value) as never,
          )
        }
        {...props}
      />
      {errors[key]?.length ? <span className="field__error">{errors[key].join(' ')}</span> : null}
    </label>
  )

  return (
    <section>
      <Link to="/admin/products">← До списку товарів</Link>
      <h1>{initial ? `Редагування: ${initial.name}` : 'Новий товар'}</h1>
      <form className="card form admin-form" onSubmit={submit} noValidate>
        <label className="field">
          <span className="field__label">Тип товару</span>
          <select
            className="select"
            value={form.type}
            disabled={initial !== null}
            onChange={(e) => {
              const type = e.target.value as ProductType
              setForm((f) => ({
                ...f,
                type,
                requiresPrescription: type === 'Medicine' ? f.requiresPrescription : false,
              }))
            }}
          >
            <option value="Medicine">Лікарський засіб</option>
            <option value="Vitamin">Вітаміни та добавки</option>
            <option value="MedicalDevice">Медичний виріб</option>
          </select>
        </label>
        {field('name', 'Назва', { maxLength: 200 })}
        <label className="field">
          <span className="field__label">Опис</span>
          <textarea
            className="input textarea"
            rows={3}
            maxLength={2000}
            value={form.description}
            onChange={(e) => set('description', e.target.value)}
          />
        </label>
        <div className="form-grid">
          {field('price', 'Ціна, грн', { type: 'number', min: 0.01, step: '0.01' })}
          {field('imageUrl', 'Посилання на зображення', { type: 'url', placeholder: 'https://…' })}
          <label className="field">
            <span className="field__label">Категорія</span>
            <select
              className="select"
              value={form.categoryId || ''}
              onChange={(e) => set('categoryId', Number(e.target.value))}
            >
              <option value="">Оберіть категорію</option>
              {flattenCategories(categories.data ?? []).map(({ category, depth }) => (
                <option key={category.id} value={category.id}>
                  {'— '.repeat(depth)}
                  {category.name}
                </option>
              ))}
            </select>
          </label>
          <label className="field">
            <span className="field__label">Виробник</span>
            <select
              className="select"
              value={form.manufacturerId || ''}
              onChange={(e) => set('manufacturerId', Number(e.target.value))}
            >
              <option value="">Оберіть виробника</option>
              {(manufacturers.data ?? []).map((m) => (
                <option key={m.id} value={m.id}>
                  {m.name} ({m.country})
                </option>
              ))}
            </select>
          </label>
        </div>

        {form.type === 'Medicine' && (
          <div className="form-grid">
            {field('activeIngredient', 'Діюча речовина', { maxLength: 200 })}
            {field('dosageForm', 'Форма випуску', { maxLength: 100 })}
            {field('strength', 'Дозування', { maxLength: 50 })}
          </div>
        )}
        {form.type === 'Vitamin' && (
          <div className="form-grid">
            {field('composition', 'Склад', { maxLength: 500 })}
            {field('dosageForm', 'Форма випуску', { maxLength: 100 })}
          </div>
        )}
        {form.type === 'MedicalDevice' && (
          <div className="form-grid">
            {field('purpose', 'Призначення', { maxLength: 300 })}
            {field('warrantyMonths', 'Гарантія, міс.', { type: 'number', min: 0, max: 120 })}
          </div>
        )}

        <div className="admin-form__flags">
          {form.type === 'Medicine' && (
            <label className="checkbox">
              <input
                type="checkbox"
                checked={form.requiresPrescription}
                onChange={(e) => set('requiresPrescription', e.target.checked)}
              />
              Відпускається за рецептом
            </label>
          )}
          <label className="checkbox">
            <input type="checkbox" checked={form.isSocial} onChange={(e) => set('isSocial', e.target.checked)} />
            Соціальний препарат (знижка для соціальної категорії)
          </label>
        </div>

        {generalErrorOf(error) && <p className="form__error">{generalErrorOf(error)}</p>}
        <div className="inline-form">
          <button
            type="submit"
            className="button"
            disabled={saving || !form.name.trim() || form.price <= 0 || !form.categoryId || !form.manufacturerId}
          >
            {initial ? 'Зберегти зміни' : 'Створити товар'}
          </button>
          <Link to="/admin/products" className="button button--ghost">
            Скасувати
          </Link>
        </div>
      </form>
    </section>
  )
}
