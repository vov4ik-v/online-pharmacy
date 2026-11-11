import { api } from './client'
import type { SavedPrescription } from './types'

export interface CreatePrescriptionPayload {
  number: string
  doctorName: string
  issuedOn: string
  validUntil: string
  note?: string
}

export const prescriptionsApi = {
  mine: (signal?: AbortSignal) => api.get<SavedPrescription[]>('/prescriptions', signal),
  create: (payload: CreatePrescriptionPayload) => api.post<SavedPrescription>('/prescriptions', payload),
  remove: (id: number) => api.delete<void>(`/prescriptions/${id}`),
}
