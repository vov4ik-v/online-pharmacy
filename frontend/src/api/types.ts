export type ProductType = 'Medicine' | 'Vitamin' | 'MedicalDevice'
export type ProductSort = 'Name' | 'PriceAsc' | 'PriceDesc'
export type UserRole = 'Customer' | 'Pharmacist' | 'Admin'

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
  hasNext: boolean
  hasPrevious: boolean
}

export interface ProductListItem {
  id: number
  name: string
  type: ProductType
  price: number
  imageUrl: string | null
  requiresPrescription: boolean
  isSocial: boolean
  categoryId: number
  categoryName: string
  manufacturerName: string
  inStock: boolean
}

export interface CategoryRef {
  id: number
  name: string
  slug: string
}

export interface Manufacturer {
  id: number
  name: string
  country: string
}

export interface ProductDetails {
  id: number
  name: string
  type: ProductType
  description: string
  price: number
  imageUrl: string | null
  requiresPrescription: boolean
  isSocial: boolean
  manufacturer: Manufacturer
  categoryPath: CategoryRef[]
  attributes: Record<string, string>
  totalAvailable: number
  pharmaciesInStock: number
}

export interface CategoryNode extends CategoryRef {
  productCount: number
  children: CategoryNode[]
}

export interface ManufacturerListItem extends Manufacturer {
  productCount: number
}

export interface Pharmacy {
  id: number
  name: string
  city: string
  address: string
  phone: string
  openingHours: string
  latitude: number
  longitude: number
  distanceKm: number | null
}

export interface PharmacyAvailability {
  pharmacy: Pharmacy
  available: number
}

export interface User {
  id: number
  email: string
  fullName: string
  phone: string | null
  role: UserRole
  pharmacyId: number | null
  deliveryCity: string | null
  deliveryAddress: string | null
}

export interface AuthResult {
  token: string
  expiresAt: string
  user: User
}

export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}
