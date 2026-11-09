import { useCallback, useState } from 'react'
import type { Location } from '../api/catalog'

export interface UserLocation {
  source: 'gps' | 'district'
  label: string
  location: Location
}

const KEY = 'pharmacy.location'

function load(): UserLocation | null {
  try {
    const raw = localStorage.getItem(KEY)
    return raw ? (JSON.parse(raw) as UserLocation) : null
  } catch {
    return null
  }
}

function save(value: UserLocation | null) {
  try {
    if (value) localStorage.setItem(KEY, JSON.stringify(value))
    else localStorage.removeItem(KEY)
  } catch {
    return
  }
}

export function useUserLocation() {
  const [userLocation, setUserLocation] = useState<UserLocation | null>(load)
  const [locating, setLocating] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const set = useCallback((value: UserLocation | null) => {
    save(value)
    setUserLocation(value)
    setError(null)
  }, [])

  const detect = useCallback(() => {
    if (!('geolocation' in navigator)) {
      setError('Браузер не підтримує визначення місцезнаходження.')
      return
    }
    setLocating(true)
    navigator.geolocation.getCurrentPosition(
      (position) => {
        setLocating(false)
        set({
          source: 'gps',
          label: 'Моє місцезнаходження',
          location: { lat: position.coords.latitude, lng: position.coords.longitude },
        })
      },
      () => {
        setLocating(false)
        setError('Не вдалося визначити місцезнаходження. Оберіть район зі списку.')
      },
      { timeout: 10000 },
    )
  }, [set])

  return { userLocation, locating, error, setLocation: set, detect }
}
