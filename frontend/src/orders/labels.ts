import type { DeliveryMethod, OrderStatus, PaymentMethod, PaymentStatus } from '../api/types'

export const orderStatusNames: Record<OrderStatus, string> = {
  New: 'Нове',
  Confirmed: 'Підтверджене',
  Assembling: 'Збирається',
  Shipped: 'Передане кур’єру',
  Delivered: 'Доставлене',
  Reserved: 'Заброньоване',
  ReadyForPickup: 'Готове до видачі',
  Completed: 'Виконане',
  Cancelled: 'Скасоване',
}

export const deliveryMethodNames: Record<DeliveryMethod, string> = {
  Courier: 'Кур’єрська доставка',
  Pickup: 'Самовивіз з аптеки',
}

export const paymentMethodNames: Record<PaymentMethod, string> = {
  CashOnDelivery: 'Під час отримання',
  Card: 'Картка онлайн',
}

export const paymentStatusNames: Record<PaymentStatus, string> = {
  Pending: 'очікує оплати',
  Paid: 'оплачено',
  Failed: 'помилка оплати',
  Refunded: 'кошти повернено',
}
