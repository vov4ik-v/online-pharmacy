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

export type CustomerCategory = 'Regular' | 'Social' | 'Premium'

export interface CartItem {
  productId: number
  name: string
  imageUrl: string | null
  manufacturerName: string
  unitPrice: number
  quantity: number
  lineTotal: number
  discount: number
  promotionTitle: string | null
  requiresPrescription: boolean
  isSocial: boolean
  available: number
}

export interface CartLoyalty {
  category: CustomerCategory
  categoryName: string
  discountDescription: string
  bonusAccrualRate: number
  bonusToAccrue: number
  courierFee: number
  freeDeliveryFrom: number | null
}

export interface Cart {
  items: CartItem[]
  totalQuantity: number
  subtotal: number
  promotionDiscount: number
  loyaltyDiscount: number
  discount: number
  total: number
  hasPrescriptionItems: boolean
  loyalty: CartLoyalty
}

export interface LoyaltyRules {
  category: CustomerCategory
  categoryName: string
  discountDescription: string
  bonusAccrualRate: number
  maxRedeemShare: number
  courierFee: number
  freeDeliveryFrom: number | null
}

export type BonusTransactionType = 'Accrual' | 'Redemption'

export interface BonusTransaction {
  id: number
  type: BonusTransactionType
  amount: number
  balanceAfter: number
  description: string
  createdAt: string
}

export interface LoyaltyCard {
  cardNumber: string
  bonusBalance: number
  issuedAt: string
  rules: LoyaltyRules
  recentTransactions: BonusTransaction[]
}
