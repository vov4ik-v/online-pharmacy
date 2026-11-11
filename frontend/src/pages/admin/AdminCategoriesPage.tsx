import { useState, type FormEvent } from 'react'
import { adminApi, flattenCategories } from '../../api/admin'
import type { AdminCategory } from '../../api/types'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'

type Editing = { mode: 'new'; parentId: number | null } | { mode: 'edit'; category: AdminCategory }

export function AdminCategoriesPage() {
  const [version, setVersion] = useState(0)
  const { data, loading, error } = useApi((signal) => adminApi.categories(signal), `admin-categories-${version}`)
  const [editing, setEditing] = useState<Editing | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const refresh = () => setVersion((v) => v + 1)
  const rows = flattenCategories(data ?? [])

  const remove = async (c: AdminCategory) => {
    setActionError(null)
    try {
      await adminApi.deleteCategory(c.id)
      refresh()
    } catch (e) {
      setActionError(e instanceof Error ? e.message : 'Не вдалося видалити')
    }
  }

  return (
    <section>
      <div className="page-head">
        <h1>Категорії</h1>
        <button type="button" className="button" onClick={() => setEditing({ mode: 'new', parentId: null })}>
          + Коренева категорія
        </button>
      </div>
      {actionError && <p className="status status--error">{actionError}</p>}
      {editing && (
        <CategoryForm
          editing={editing}
          categories={data ?? []}
          onDone={() => {
            setEditing(null)
            refresh()
          }}
          onCancel={() => setEditing(null)}
        />
      )}
      <StatusMessage loading={loading && !data} error={error} />
      {rows.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Назва</th>
                <th>Slug</th>
                <th className="table__num">Товарів</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {rows.map(({ category: c, depth }) => (
                <tr key={c.id}>
                  <td style={{ paddingLeft: `${0.6 + depth * 1.4}rem` }}>
                    {depth > 0 ? '└ ' : ''}
                    {c.name}
                  </td>
                  <td className="muted">{c.slug}</td>
                  <td className="table__num">{c.productCount}</td>
                  <td className="table__actions">
                    <button
                      type="button"
                      className="button button--small button--ghost"
                      onClick={() => setEditing({ mode: 'new', parentId: c.id })}
                    >
                      + Підкатегорія
                    </button>
                    <button
                      type="button"
                      className="button button--small button--ghost"
                      onClick={() => setEditing({ mode: 'edit', category: c })}
                    >
                      Змінити
                    </button>
                    {c.productCount === 0 && c.childCount === 0 && (
                      <button
                        type="button"
                        className="cart-line__remove"
                        aria-label="Видалити"
                        onClick={() => remove(c)}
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

function CategoryForm({
  editing,
  categories,
  onDone,
  onCancel,
}: {
  editing: Editing
  categories: AdminCategory[]
  onDone: () => void
  onCancel: () => void
}) {
  const initial = editing.mode === 'edit' ? editing.category : null
  const [name, setName] = useState(initial?.name ?? '')
  const [slug, setSlug] = useState(initial?.slug ?? '')
  const [parentId, setParentId] = useState<number | null>(
    initial ? initial.parentId : editing.mode === 'new' ? editing.parentId : null,
  )
  const [error, setError] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    try {
      const payload = { name: name.trim(), slug: slug.trim(), parentId }
      if (initial) await adminApi.updateCategory(initial.id, payload)
      else await adminApi.createCategory(payload)
      onDone()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    }
  }

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>{initial ? `Редагування «${initial.name}»` : 'Нова категорія'}</h2>
      <div className="form-grid">
        <label className="field">
          <span className="field__label">Назва</span>
          <input className="input" value={name} maxLength={100} onChange={(e) => setName(e.target.value)} />
        </label>
        <label className="field">
          <span className="field__label">Slug (для адреси)</span>
          <input
            className="input"
            value={slug}
            maxLength={100}
            placeholder="pain-relief"
            onChange={(e) => setSlug(e.target.value)}
          />
        </label>
        <label className="field field--wide">
          <span className="field__label">Батьківська категорія</span>
          <select
            className="select"
            value={parentId ?? ''}
            onChange={(e) => setParentId(e.target.value ? Number(e.target.value) : null)}
          >
            <option value="">— коренева —</option>
            {flattenCategories(categories)
              .filter(({ category }) => category.id !== initial?.id)
              .map(({ category, depth }) => (
                <option key={category.id} value={category.id}>
                  {'— '.repeat(depth)}
                  {category.name}
                </option>
              ))}
          </select>
        </label>
      </div>
      {error && <p className="form__error">{error}</p>}
      <div className="inline-form">
        <button type="submit" className="button" disabled={name.trim().length < 2 || !slug.trim()}>
          Зберегти
        </button>
        <button type="button" className="button button--ghost" onClick={onCancel}>
          Скасувати
        </button>
      </div>
    </form>
  )
}
