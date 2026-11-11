import { api, toQueryString } from './client'
import type { AppNotification, AvailabilitySubscription, NotificationPage } from './types'

export const notificationsApi = {
  list: (params: { unreadOnly?: boolean; page?: number; pageSize?: number }, signal?: AbortSignal) =>
    api.get<NotificationPage>(`/notifications${toQueryString({ ...params })}`, signal),
  unreadCount: (signal?: AbortSignal) => api.get<number>('/notifications/unread-count', signal),
  markRead: (id: number) => api.patch<AppNotification>(`/notifications/${id}/read`),
  markAllRead: () => api.patch<number>('/notifications/read-all'),
}

export const subscriptionsApi = {
  mine: (signal?: AbortSignal) => api.get<AvailabilitySubscription[]>('/subscriptions', signal),
  subscribe: (productId: number, pharmacyId?: number) =>
    api.post<AvailabilitySubscription>('/subscriptions', { productId, pharmacyId }),
  unsubscribe: (id: number) => api.delete<void>(`/subscriptions/${id}`),
}
