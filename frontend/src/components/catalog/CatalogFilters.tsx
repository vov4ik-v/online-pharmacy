import type { ProductSearchParams } from '../../api/catalog'
import type { CategoryNode, ManufacturerListItem } from '../../api/types'
import { CategoryTree } from './CategoryTree'
import { PriceRange } from './PriceRange'

interface Props {
  params: ProductSearchParams
  categories: CategoryNode[]
  manufacturers: ManufacturerListItem[]
  onChange: (changes: Partial<ProductSearchParams>) => void
  onReset: () => void
}

const prescriptionOptions: { value: string; label: string }[] = [
  { value: '', label: 'Усі' },
  { value: 'false', label: 'Без рецепта' },
  { value: 'true', label: 'За рецептом' },
]

export function CatalogFilters({ params, categories, manufacturers, onChange, onReset }: Props) {
  const hasFilters =
    params.categoryId !== undefined ||
    params.manufacturerId !== undefined ||
    params.minPrice !== undefined ||
    params.maxPrice !== undefined ||
    params.prescription !== undefined ||
    params.inStock === true ||
    Boolean(params.search)

  const prescriptionValue = params.prescription === undefined ? '' : String(params.prescription)

  return (
    <aside className="filters card">
      <div className="filters__group">
        <h3>Категорії</h3>
        <CategoryTree
          nodes={categories}
          selectedId={params.categoryId}
          onSelect={(categoryId) => onChange({ categoryId })}
        />
      </div>

      <div className="filters__group">
        <h3>Виробник</h3>
        <select
          className="select"
          value={params.manufacturerId ?? ''}
          onChange={(e) => onChange({ manufacturerId: e.target.value ? Number(e.target.value) : undefined })}
        >
          <option value="">Усі виробники</option>
          {manufacturers.map((m) => (
            <option key={m.id} value={m.id}>
              {m.name} ({m.productCount})
            </option>
          ))}
        </select>
      </div>

      <div className="filters__group">
        <h3>Ціна, грн</h3>
        <PriceRange
          min={params.minPrice}
          max={params.maxPrice}
          onApply={(minPrice, maxPrice) => onChange({ minPrice, maxPrice })}
        />
      </div>

      <div className="filters__group">
        <h3>Рецептурність</h3>
        <div className="segmented">
          {prescriptionOptions.map((o) => (
            <label
              key={o.value}
              className={prescriptionValue === o.value ? 'segmented__item segmented__item--active' : 'segmented__item'}
            >
              <input
                type="radio"
                name="prescription"
                value={o.value}
                checked={prescriptionValue === o.value}
                onChange={() => onChange({ prescription: o.value === '' ? undefined : o.value === 'true' })}
              />
              {o.label}
            </label>
          ))}
        </div>
      </div>

      <div className="filters__group">
        <label className="checkbox">
          <input
            type="checkbox"
            checked={params.inStock === true}
            onChange={(e) => onChange({ inStock: e.target.checked || undefined })}
          />
          Тільки в наявності
        </label>
      </div>

      {hasFilters && (
        <button type="button" className="button button--ghost filters__reset" onClick={onReset}>
          Скинути фільтри
        </button>
      )}
    </aside>
  )
}
