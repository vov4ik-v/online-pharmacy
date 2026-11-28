import type {
  DeliveryMethod,
  OrderAction,
  OrderStatus,
  PaymentMethod,
  PaymentStatus,
} from '../api/types'

export const orderStatusNames: Record<OrderStatus, string> = {
  New: 'Нове',
  Confirmed: 'Підтверджене',
  Shipped: 'Передане кур’єру',
  ReadyForPickup: 'Готове до видачі',
  Completed: 'Виконане',
  Cancelled: 'Скасоване',
}

export const deliveryMethodNames: Record<DeliveryMethod, string> = {
  Courier: 'Кур’єрська доставка',
  Pickup: 'Самовивіз з аптеки',
}

export const paymentMethodNames: Record<PaymentMethod, string> = {
  CashOnDelivery: 'Готівкою при отриманні',
  CardOnDelivery: 'Карткою при отриманні',
}

export const paymentStatusNames: Record<PaymentStatus, string> = {
  Pending: 'очікує оплати',
  Paid: 'оплачено',
  Cancelled: 'скасовано',
}

export const orderActionNames: Record<OrderAction, string> = {
  Confirm: 'Підтвердити',
  Ship: 'Передати кур’єру',
  MarkReadyForPickup: 'Готове до видачі',
  Complete: 'Виконано',
  Cancel: 'Скасувати',
}
