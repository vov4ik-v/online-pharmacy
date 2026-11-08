import { api, toQueryString } from './client'
import type {
  CategoryNode,
  ManufacturerListItem,
  PagedResult,
  Pharmacy,
  PharmacyAvailability,
  ProductDetails,
  ProductListItem,
  ProductSort,
} from './types'

export interface ProductSearchParams {
  search?: string
  categoryId?: number
  manufacturerId?: number
  minPrice?: number
  maxPrice?: number
  prescription?: boolean
  inStock?: boolean
  sort?: ProductSort
  page?: number
  pageSize?: number
}

export interface Location {
  lat: number
  lng: number
}

export const catalogApi = {
  searchProducts: (params: ProductSearchParams, signal?: AbortSignal) =>
    api.get<PagedResult<ProductListItem>>(`/products${toQueryString({ ...params })}`, signal),
  getProduct: (id: number, signal?: AbortSignal) => api.get<ProductDetails>(`/products/${id}`, signal),
  getAvailability: (id: number, location?: Location, signal?: AbortSignal) =>
    api.get<PharmacyAvailability[]>(`/products/${id}/availability${toQueryString({ ...location })}`, signal),
  getCategories: (signal?: AbortSignal) => api.get<CategoryNode[]>('/categories', signal),
  getManufacturers: (signal?: AbortSignal) => api.get<ManufacturerListItem[]>('/manufacturers', signal),
  getPharmacies: (location?: Location, signal?: AbortSignal) =>
    api.get<Pharmacy[]>(`/pharmacies${toQueryString({ ...location })}`, signal),
}
