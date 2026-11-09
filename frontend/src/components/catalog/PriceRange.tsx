import { useState, type FormEvent } from 'react'

interface Props {
  min?: number
  max?: number
  onApply: (min: number | undefined, max: number | undefined) => void
}

const parse = (value: string) => {
  const n = Number(value.replace(',', '.'))
  return value.trim() === '' || !Number.isFinite(n) || n < 0 ? undefined : n
}

export function PriceRange({ min, max, onApply }: Props) {
  const external = `${min ?? ''}|${max ?? ''}`
  const [synced, setSynced] = useState(external)
  const [from, setFrom] = useState(min?.toString() ?? '')
  const [to, setTo] = useState(max?.toString() ?? '')

  if (external !== synced) {
    setSynced(external)
    setFrom(min?.toString() ?? '')
    setTo(max?.toString() ?? '')
  }

  const minValue = parse(from)
  const maxValue = parse(to)
  const invalid = minValue !== undefined && maxValue !== undefined && minValue > maxValue

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    if (!invalid) onApply(minValue, maxValue)
  }

  return (
    <form className="price-range" onSubmit={handleSubmit}>
      <div className="price-range__inputs">
        <input
          className="input"
          inputMode="decimal"
          placeholder="від"
          value={from}
          onChange={(e) => setFrom(e.target.value)}
          aria-label="Ціна від"
        />
        <span className="muted">—</span>
        <input
          className="input"
          inputMode="decimal"
          placeholder="до"
          value={to}
          onChange={(e) => setTo(e.target.value)}
          aria-label="Ціна до"
        />
      </div>
      {invalid && <p className="field__error">Мінімальна ціна більша за максимальну.</p>}
      <button className="button button--ghost button--small" type="submit" disabled={invalid}>
        Застосувати
      </button>
    </form>
  )
}
