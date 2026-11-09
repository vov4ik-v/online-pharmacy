import { useCallback, useMemo } from 'react'
import { useSearchParams } from 'react-router'
import type { ProductSearchParams } from '../api/catalog'
import type { ProductSort } from '../api/types'

const sorts: ProductSort[] = ['Name', 'PriceAsc', 'PriceDesc']

const toNumber = (value: string | null) => {
  if (value === null || value.trim() === '') return undefined
  const n = Number(value)
  return Number.isFinite(n) ? n : undefined
}

const toBool = (value: string | null) => (value === 'true' ? true : value === 'false' ? false : undefined)

export type CatalogParamKey = keyof ProductSearchParams

export function useCatalogParams() {
  const [searchParams, setSearchParams] = useSearchParams()

  const params = useMemo<ProductSearchParams>(() => {
    const sort = searchParams.get('sort') as ProductSort | null
    return {
      search: searchParams.get('search') ?? undefined,
      categoryId: toNumber(searchParams.get('categoryId')),
      manufacturerId: toNumber(searchParams.get('manufacturerId')),
      minPrice: toNumber(searchParams.get('minPrice')),
      maxPrice: toNumber(searchParams.get('maxPrice')),
      prescription: toBool(searchParams.get('prescription')),
      inStock: searchParams.get('inStock') === 'true' ? true : undefined,
      sort: sort && sorts.includes(sort) ? sort : undefined,
      page: toNumber(searchParams.get('page')),
      pageSize: 12,
    }
  }, [searchParams])

  const update = useCallback(
    (changes: Partial<ProductSearchParams>) => {
      setSearchParams((current) => {
        const next = new URLSearchParams(current)
        for (const [key, value] of Object.entries(changes)) {
          if (value === undefined || value === null || value === '' || value === false) next.delete(key)
          else next.set(key, String(value))
        }
        if (!('page' in changes)) next.delete('page')
        return next
      })
    },
    [setSearchParams],
  )

  const reset = useCallback(() => setSearchParams(new URLSearchParams()), [setSearchParams])

  return { params, key: searchParams.toString(), update, reset }
}
