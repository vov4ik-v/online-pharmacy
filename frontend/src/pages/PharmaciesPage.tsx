import { catalogApi } from '../api/catalog'
import { useApi } from '../api/useApi'
import { LocationPicker } from '../components/LocationPicker'
import { StatusMessage } from '../components/StatusMessage'
import { useUserLocation } from '../location/useUserLocation'
import { formatDistance } from '../utils/format'

export function PharmaciesPage() {
  const { userLocation, locating, error, setLocation, detect } = useUserLocation()
  const location = userLocation?.location
  const pharmacies = useApi(
    (signal) => catalogApi.getPharmacies(location, signal),
    `pharmacies-${location?.lat}-${location?.lng}`,
  )

  return (
    <section>
      <div className="page-head">
        <h1>Аптеки мережі</h1>
        <LocationPicker
          value={userLocation}
          locating={locating}
          error={error}
          onChange={setLocation}
          onDetect={detect}
        />
      </div>
      <StatusMessage
        loading={pharmacies.loading && !pharmacies.data}
        error={pharmacies.error}
        empty={pharmacies.data?.length === 0}
      />
      <div className="pharmacy-grid">
        {pharmacies.data?.map((p) => (
          <div key={p.id} className="card">
            <h3>{p.name}</h3>
            <p>
              {p.city}, {p.address}
            </p>
            <p className="muted">{p.openingHours}</p>
            <p className="muted">{p.phone}</p>
            {p.distanceKm !== null && <p className="availability__distance">{formatDistance(p.distanceKm)} від вас</p>}
          </div>
        ))}
      </div>
    </section>
  )
}
