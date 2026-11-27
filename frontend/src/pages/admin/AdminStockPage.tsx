import { useState, type FormEvent } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import type { ProductListItem } from '../../api/types'
import { useApi } from '../../api/useApi'
import { ProductPicker } from '../../components/catalog/ProductPicker'
import { StockManager } from '../../components/admin/StockManager'
import { StatusMessage } from '../../components/StatusMessage'

export function AdminStockPage() {
  const [params, setParams] = useSearchParams()
  const pharmacies = useApi((signal) => adminApi.pharmacies(signal), 'admin-stock-pharmacies')
  const pharmacyId = Number(params.get('pharmacy') ?? pharmacies.data?.[0]?.id ?? 0)
  const [version, setVersion] = useState(0)

  if (!pharmacies.data) return <StatusMessage loading={pharmacies.loading} error={pharmacies.error} />

  return (
    <section className="admin-stock">
      <div className="page-head">
        <h1>Залишки</h1>
        <select
          className="select"
          value={pharmacyId}
          onChange={(e) => setParams({ pharmacy: e.target.value })}
          aria-label="Аптека"
        >
          {pharmacies.data.map((p) => (
            <option key={p.id} value={p.id}>
              {p.name}
            </option>
          ))}
        </select>
      </div>
      {pharmacyId > 0 && (
        <>
          <AddToAssortment pharmacyId={pharmacyId} onAdded={() => setVersion((v) => v + 1)} />
          <StockManager
            scopeKey={`admin-${pharmacyId}`}
            version={version}
            load={(query, signal) => adminApi.stocks(pharmacyId, query, signal)}
            save={(productId, quantity) => adminApi.setStock(pharmacyId, productId, quantity)}
          />
        </>
      )}
    </section>
  )
}

function AddToAssortment({ pharmacyId, onAdded }: { pharmacyId: number; onAdded: () => void }) {
  const [product, setProduct] = useState<ProductListItem | null>(null)
  const [quantity, setQuantity] = useState(10)
  const [message, setMessage] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    if (!product) return
    setError(null)
    try {
      const saved = await adminApi.setStock(pharmacyId, product.id, quantity)
      setMessage(`«${saved.productName}»: тепер ${saved.quantity} шт.`)
      setProduct(null)
      onAdded()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося зберегти')
    }
  }

  return (
    <form className="card form admin-form admin-inline-form" onSubmit={submit} noValidate>
      <h2>Додати або поповнити товар</h2>
      <div className="add-stock">
        <ProductPicker value={product} onChange={setProduct} />
        <input
          className="input"
          type="number"
          min={0}
          value={quantity}
          onChange={(e) => setQuantity(Number(e.target.value))}
          aria-label="Кількість"
        />
        <button type="submit" className="button" disabled={!product || quantity < 0}>
          Встановити кількість
        </button>
      </div>
      {message && <p className="status">{message}</p>}
      {error && <p className="form__error">{error}</p>}
    </form>
  )
}
