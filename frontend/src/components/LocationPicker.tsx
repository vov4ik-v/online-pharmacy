import { lvivDistricts } from '../location/districts'
import type { UserLocation } from '../location/useUserLocation'

interface Props {
  value: UserLocation | null
  locating: boolean
  error: string | null
  onChange: (value: UserLocation | null) => void
  onDetect: () => void
}

export function LocationPicker({ value, locating, error, onChange, onDetect }: Props) {
  const selectedDistrict = value?.source === 'district' ? lvivDistricts.find((d) => d.name === value.label)?.id : ''

  return (
    <div className="location-picker">
      <button type="button" className="button button--ghost button--small" onClick={onDetect} disabled={locating}>
        {locating ? 'Визначаємо…' : '📍 Де я?'}
      </button>
      <select
        className="select"
        value={selectedDistrict ?? ''}
        aria-label="Район"
        onChange={(e) => {
          const district = lvivDistricts.find((d) => d.id === e.target.value)
          onChange(district ? { source: 'district', label: district.name, location: district.location } : null)
        }}
      >
        <option value="">{value?.source === 'gps' ? value.label : 'Оберіть район Львова'}</option>
        {lvivDistricts.map((d) => (
          <option key={d.id} value={d.id}>
            {d.name}
          </option>
        ))}
      </select>
      {error && <p className="field__error">{error}</p>}
    </div>
  )
}
