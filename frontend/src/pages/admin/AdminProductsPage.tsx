import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import { useApi } from '../../api/useApi'
import { SearchBox } from '../../components/catalog/SearchBox'
import { ProductBadges } from '../../components/catalog/ProductBadges'
import { Pagination } from '../../components/Pagination'
import { StatusMessage } from '../../components/StatusMessage'
import { formatPrice } from '../../utils/format'

const typeNames = { Medicine: 'Ліки', Vitamin: 'Вітаміни', MedicalDevice: 'Мед. вироби' } as const

export function AdminProductsPage() {
  const [params, setParams] = useSearchParams()
  const search = params.get('search') ?? ''
  const page = Number(params.get('page') ?? 1)
  const [version, setVersion] = useState(0)
  const [error, setError] = useState<string | null>(null)
  const [confirmId, setConfirmId] = useState<number | null>(null)

  const {
    data,
    loading,
    error: loadError,
  } = useApi(
    (signal) => catalogApi.searchProducts({ search: search || undefined, page, pageSize: 20 }, signal),
    `admin-products-${search}-${page}-${version}`,
  )

  const remove = async (id: number) => {
    setError(null)
    try {
      await adminApi.deleteProduct(id)
      setVersion((v) => v + 1)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося видалити')
    } finally {
      setConfirmId(null)
    }
  }

  return (
    <section>
      <div className="page-head">
        <h1>Товари</h1>
        <SearchBox value={search} onSearch={(v) => setParams(v ? { search: v } : {})} />
        <Link to="/admin/products/new" className="button">
          + Новий товар
        </Link>
      </div>
      {error && <p className="status status--error">{error}</p>}
      <StatusMessage loading={loading && !data} error={loadError} empty={data?.items.length === 0} />
      {data && data.items.length > 0 && (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Назва</th>
                <th>Тип</th>
                <th>Категорія</th>
                <th className="table__num">Ціна</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {data.items.map((p) => (
                <tr key={p.id}>
                  <td>
                    <Link to={`/admin/products/${p.id}`}>{p.name}</Link>
                    <div className="muted">{p.manufacturerName}</div>
                    <ProductBadges
                      requiresPrescription={p.requiresPrescription}
                      isSocial={p.isSocial}
                      inStock={p.inStock}
                    />
                  </td>
                  <td>{typeNames[p.type]}</td>
                  <td>{p.categoryName}</td>
                  <td className="table__num">{formatPrice(p.price)}</td>
                  <td className="table__actions">
                    {confirmId === p.id ? (
                      <>
                        <button
                          type="button"
                          className="button button--small button--danger"
                          onClick={() => remove(p.id)}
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
                        onClick={() => setConfirmId(p.id)}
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
      {data && (
        <Pagination
          page={data.page}
          totalPages={data.totalPages}
          onChange={(p) => setParams({ ...(search ? { search } : {}), page: String(p) })}
        />
      )}
    </section>
  )
}
