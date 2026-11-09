import type { Location } from '../api/catalog'

export interface District {
  id: string
  name: string
  location: Location
}

export const lvivDistricts: District[] = [
  { id: 'center', name: 'Центр (площа Ринок)', location: { lat: 49.8419, lng: 24.0315 } },
  { id: 'sykhiv', name: 'Сихів', location: { lat: 49.7825, lng: 24.0566 } },
  { id: 'lychakiv', name: 'Личаків', location: { lat: 49.8355, lng: 24.0702 } },
  { id: 'frankivskyi', name: 'Франківський', location: { lat: 49.8175, lng: 24.0035 } },
  { id: 'zaliznychnyi', name: 'Залізничний', location: { lat: 49.835, lng: 23.98 } },
  { id: 'shevchenkivskyi', name: 'Шевченківський', location: { lat: 49.865, lng: 24.005 } },
]
