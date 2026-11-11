import { useEffect, useState } from 'react'
import { catalogApi } from '../../api/catalog'
import type { ProductListItem } from '../../api/types'

interface Props {
  value: ProductListItem | null
  onChange: (product: ProductListItem | null) => void
}

export function ProductPicker({ value, onChange }: Props) {
  const [query, setQuery] = useState('')
  const [results, setResults] = useState<ProductListItem[]>([])

  useEffect(() => {
    if (value || query.trim().length < 2) return
    const controller = new AbortController()
    const timer = setTimeout(() => {
      catalogApi
        .searchProducts({ search: query.trim(), pageSize: 6 }, controller.signal)
        .then((r) => setResults(r.items))
        .catch(() => undefined)
    }, 250)
    return () => {
      controller.abort()
      clearTimeout(timer)
    }
  }, [query, value])

  if (value)
    return (
      <div className="product-picker__selected">
        <span>{value.name}</span>
        <button type="button" className="button button--small button--ghost" onClick={() => onChange(null)}>
          Змінити
        </button>
      </div>
    )

  const visible = query.trim().length < 2 ? [] : results

  return (
    <div className="product-picker">
      <input
        className="input"
        type="search"
        placeholder="Почніть вводити назву препарату"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        aria-label="Пошук препарату"
      />
      {visible.length > 0 && (
        <ul className="product-picker__results" role="listbox">
          {visible.map((p) => (
            <li key={p.id}>
              <button
                type="button"
                onClick={() => {
                  onChange(p)
                  setQuery('')
                  setResults([])
                }}
              >
                {p.name} <span className="muted">· {p.manufacturerName}</span>
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
