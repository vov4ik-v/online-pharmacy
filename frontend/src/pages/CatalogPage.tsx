import { useState } from 'react'
import { catalogApi } from '../api/catalog'
import type { ProductSort } from '../api/types'
import { useApi } from '../api/useApi'
import { useCatalogParams } from '../catalog/useCatalogParams'
import { CatalogFilters } from '../components/catalog/CatalogFilters'
import { ProductCard } from '../components/catalog/ProductCard'
import { SearchBox } from '../components/catalog/SearchBox'
import { Pagination } from '../components/Pagination'
import { StatusMessage } from '../components/StatusMessage'

const sortOptions: { value: ProductSort; label: string }[] = [
  { value: 'Name', label: 'За назвою' },
  { value: 'PriceAsc', label: 'Спочатку дешевші' },
  { value: 'PriceDesc', label: 'Спочатку дорожчі' },
]

export function CatalogPage() {
  const { params, key, update, reset } = useCatalogParams()
  const result = useApi((signal) => catalogApi.searchProducts(params, signal), key)
  const categories = useApi((signal) => catalogApi.getCategories(signal), 'categories')
  const manufacturers = useApi((signal) => catalogApi.getManufacturers(signal), 'manufacturers')
  const [filtersOpen, setFiltersOpen] = useState(false)
  const data = result.data

  const changePage = (page: number) => {
    update({ page })
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  return (
    <section className="catalog">
      <div className="catalog__toolbar">
        <h1>Каталог</h1>
        <SearchBox value={params.search ?? ''} onSearch={(search) => update({ search })} />
        <label className="catalog__sort">
          <span className="muted">Сортування</span>
          <select
            className="select"
            value={params.sort ?? 'Name'}
            onChange={(e) => update({ sort: e.target.value === 'Name' ? undefined : (e.target.value as ProductSort) })}
          >
            {sortOptions.map((o) => (
              <option key={o.value} value={o.value}>
                {o.label}
              </option>
            ))}
          </select>
        </label>
      </div>

      <button
        type="button"
        className="button button--ghost catalog__filters-toggle"
        aria-expanded={filtersOpen}
        onClick={() => setFiltersOpen((open) => !open)}
      >
        {filtersOpen ? 'Сховати фільтри' : 'Фільтри'}
      </button>

      <div className={filtersOpen ? 'catalog__body catalog__body--filters-open' : 'catalog__body'}>
        <CatalogFilters
          params={params}
          categories={categories.data ?? []}
          manufacturers={manufacturers.data ?? []}
          onChange={update}
          onReset={reset}
        />
        <div className="catalog__results">
          {data && (
            <p className="muted catalog__count">
              Знайдено товарів: {data.totalCount}
              {params.search ? ` за запитом «${params.search}»` : ''}
            </p>
          )}

          <StatusMessage
            loading={result.loading && !data}
            error={result.error}
            empty={data?.items.length === 0}
            emptyText="За цими умовами товарів не знайдено."
          />

          <div className={result.loading && data ? 'product-grid product-grid--loading' : 'product-grid'}>
            {data?.items.map((p) => (
              <ProductCard key={p.id} product={p} />
            ))}
          </div>

          {data && <Pagination page={data.page} totalPages={data.totalPages} onChange={changePage} />}
        </div>
      </div>
    </section>
  )
}
