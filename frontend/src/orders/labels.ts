import type {
  DeliveryMethod,
  OrderAction,
  OrderStatus,
  PaymentMethod,
  PaymentStatus,
  PrescriptionStatus,
} from '../api/types'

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

export const orderActionNames: Record<OrderAction, string> = {
  Confirm: 'Підтвердити',
  StartAssembling: 'Почати збирати',
  Ship: 'Передати кур’єру',
  MarkDelivered: 'Доставлено',
  MarkReadyForPickup: 'Готове до видачі',
  Complete: 'Видати клієнту',
  Cancel: 'Скасувати',
}

export const prescriptionStatusNames: Record<PrescriptionStatus, string> = {
  Pending: 'очікує перевірки',
  Approved: 'підтверджено',
  Rejected: 'відхилено',
}
