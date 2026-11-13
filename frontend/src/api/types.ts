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

export interface CheckoutIssue {
  code: string
  message: string
  productId: number | null
}

export interface ProblemDetails {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
  issues?: CheckoutIssue[]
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

export type DeliveryMethod = 'Courier' | 'Pickup'
export type PaymentMethod = 'CashOnDelivery' | 'Card'
export type PaymentStatus = 'Pending' | 'Paid' | 'Failed' | 'Refunded'
export type OrderStatus =
  | 'New'
  | 'Confirmed'
  | 'Assembling'
  | 'Shipped'
  | 'Delivered'
  | 'Reserved'
  | 'ReadyForPickup'
  | 'Completed'
  | 'Cancelled'

export interface CheckoutPayload {
  delivery: {
    method: DeliveryMethod
    pharmacyId?: number
    city?: string
    address?: string
    recipientName: string
    recipientPhone: string
  }
  paymentMethod: PaymentMethod
  card?: { number: string; holder: string }
  bonusesToRedeem: number
  prescriptionId?: number
  newPrescription?: { number: string; doctorName: string; issuedOn: string; validUntil: string }
  comment?: string
}

export interface DeliveryOption {
  method: DeliveryMethod
  name: string
  fee: number
  estimate: string
}

export interface CheckoutPreviewLine {
  productId: number
  name: string
  unitPrice: number
  quantity: number
  discount: number
  promotionTitle: string | null
  total: number
  requiresPrescription: boolean
}

export interface CheckoutPreview {
  lines: CheckoutPreviewLine[]
  subtotal: number
  promotionDiscount: number
  loyaltyDiscount: number
  bonusBalance: number
  maxBonusesToRedeem: number
  bonusesRedeemed: number
  deliveryFee: number
  total: number
  bonusesToAccrue: number
  requiresPrescription: boolean
  deliveryOptions: DeliveryOption[]
  issues: CheckoutIssue[]
}

export interface OrderItem {
  productId: number
  name: string
  unitPrice: number
  quantity: number
  discount: number
  lineTotal: number
  requiresPrescription: boolean
}

export type OrderAction =
  'Confirm' | 'StartAssembling' | 'Ship' | 'MarkDelivered' | 'MarkReadyForPickup' | 'Complete' | 'Cancel'

export type PrescriptionStatus = 'Pending' | 'Approved' | 'Rejected'

export interface OrderPrescription {
  id: number
  number: string
  doctorName: string
  issuedOn: string
  validUntil: string
  status: PrescriptionStatus
  reviewComment: string | null
}

export interface OrderStatusChange {
  from: OrderStatus | null
  to: OrderStatus
  changedAt: string
  comment: string | null
}

export interface Order {
  id: number
  number: string
  status: OrderStatus
  createdAt: string
  delivery: {
    method: DeliveryMethod
    city: string | null
    address: string | null
    pharmacyId: number | null
    pharmacyName: string | null
    pharmacyAddress: string | null
    recipientName: string
    recipientPhone: string
  }
  items: OrderItem[]
  subtotal: number
  discount: number
  deliveryFee: number
  bonusesRedeemed: number
  bonusesToAccrue: number
  total: number
  payment: { method: PaymentMethod; status: PaymentStatus; amount: number; paidAt: string | null } | null
  prescriptionNumber: string | null
  prescription: OrderPrescription | null
  requiresPrescription: boolean
  comment: string | null
  cancellationReason: string | null
  canCancel: boolean
  availableActions: OrderAction[]
  history: OrderStatusChange[]
  customerName: string | null
  customerEmail: string | null
}

export interface OrderListItem {
  id: number
  number: string
  status: OrderStatus
  createdAt: string
  deliveryMethod: DeliveryMethod
  itemsCount: number
  total: number
}

export interface StaffOrderListItem {
  id: number
  number: string
  status: OrderStatus
  createdAt: string
  deliveryMethod: DeliveryMethod
  pharmacyId: number | null
  customerName: string
  itemsCount: number
  total: number
  requiresPrescription: boolean
  prescriptionStatus: PrescriptionStatus | null
  pharmacyName: string | null
}

export interface PharmacyStockItem {
  productId: number
  productName: string
  manufacturerName: string
  requiresPrescription: boolean
  quantity: number
  reserved: number
  available: number
  isLow: boolean
}

export type NotificationType =
  'OrderStatusChanged' | 'BackInStock' | 'BonusAccrued' | 'Promotion' | 'MedicationReminder'

export interface AppNotification {
  id: number
  type: NotificationType
  title: string
  message: string
  link: string | null
  isRead: boolean
  createdAt: string
}

export interface NotificationPage {
  items: PagedResult<AppNotification>
  unreadCount: number
}

export interface AvailabilitySubscription {
  id: number
  productId: number
  productName: string
  pharmacyId: number | null
  pharmacyName: string | null
  createdAt: string
}

export interface RepeatOrderNote {
  productId: number
  productName: string
  requested: number
  added: number
  reason: string
}

export interface RepeatOrderResult {
  cart: Cart
  addedItems: number
  notes: RepeatOrderNote[]
  delivery: Order['delivery']
}

export interface SavedPrescription {
  id: number
  number: string
  doctorName: string
  note: string | null
  issuedOn: string
  validUntil: string
  status: PrescriptionStatus
  reviewComment: string | null
  isValidToday: boolean
  isUsed: boolean
  createdAt: string
}

export interface MedicationReminder {
  id: number
  productId: number
  productName: string
  intervalDays: number
  note: string | null
  nextRemindAt: string
  lastSentAt: string | null
  isActive: boolean
}

export interface AdminDashboard {
  products: number
  pharmacies: number
  customers: number
  pharmacists: number
  ordersToday: number
  revenueToday: number
  revenueMonth: number
  pendingPrescriptions: number
  lowStockPositions: number
  activePromotions: number
  ordersByStatus: { status: OrderStatus; count: number }[]
}

export interface AdminProduct {
  id: number
  type: ProductType
  name: string
  description: string
  price: number
  imageUrl: string | null
  categoryId: number
  manufacturerId: number
  isSocial: boolean
  requiresPrescription: boolean
  activeIngredient: string | null
  dosageForm: string | null
  strength: string | null
  composition: string | null
  purpose: string | null
  warrantyMonths: number | null
}

export type SaveProductPayload = Omit<AdminProduct, 'id'>

export interface AdminCategory {
  id: number
  name: string
  slug: string
  parentId: number | null
  productCount: number
  childCount: number
}

export interface AdminPharmacy {
  id: number
  name: string
  city: string
  address: string
  phone: string
  openingHours: string
  latitude: number
  longitude: number
  pharmacists: number
  positions: number
  activeOrders: number
}

export type SavePharmacyPayload = Omit<AdminPharmacy, 'id' | 'pharmacists' | 'positions' | 'activeOrders'>

export interface Pharmacist {
  id: number
  email: string
  fullName: string
  phone: string | null
  pharmacyId: number
  pharmacyName: string
}

export interface AdminPromotion {
  id: number
  title: string
  description: string | null
  discountPercent: number
  productId: number | null
  categoryId: number | null
  startsAt: string
  endsAt: string
  isEnabled: boolean
  isActiveNow: boolean
}

export type SavePromotionPayload = Omit<AdminPromotion, 'id' | 'isEnabled' | 'isActiveNow'>

export interface AdminCustomer {
  id: number
  email: string
  fullName: string
  phone: string | null
  cardNumber: string | null
  category: CustomerCategory | null
  bonusBalance: number
  ordersCount: number
  ordersTotal: number
  createdAt: string
}

export type ReportColumnKind = 'Text' | 'Number' | 'Money' | 'Percent' | 'Date'

export interface ReportInfo {
  code: string
  title: string
  description: string
  usesPeriod: boolean
}

export interface ReportResult {
  code: string
  title: string
  subtitle: string | null
  columns: { key: string; title: string; kind: ReportColumnKind }[]
  rows: (string | number | null)[][]
  summary: { label: string; value: number; kind: ReportColumnKind }[]
  generatedAt: string
}
