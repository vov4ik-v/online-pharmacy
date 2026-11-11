import { api } from './client'
import type { MedicationReminder } from './types'

export interface ReminderPayload {
  productId: number
  intervalDays: number
  nextRemindAt: string
  note?: string
}

export const remindersApi = {
  mine: (signal?: AbortSignal) => api.get<MedicationReminder[]>('/reminders', signal),
  create: (payload: ReminderPayload) => api.post<MedicationReminder>('/reminders', payload),
  update: (id: number, payload: ReminderPayload) => api.put<MedicationReminder>(`/reminders/${id}`, payload),
  setActive: (id: number, active: boolean) => api.patch<MedicationReminder>(`/reminders/${id}/active`, { active }),
  remove: (id: number) => api.delete<void>(`/reminders/${id}`),
}
