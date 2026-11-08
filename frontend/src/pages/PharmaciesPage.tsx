import { catalogApi } from '../api/catalog'
import { useApi } from '../api/useApi'
import { StatusMessage } from '../components/StatusMessage'

export function PharmaciesPage() {
  const pharmacies = useApi((signal) => catalogApi.getPharmacies(undefined, signal), 'pharmacies')

  return (
    <section>
      <h1>Аптеки мережі</h1>
      <StatusMessage loading={pharmacies.loading} error={pharmacies.error} empty={pharmacies.data?.length === 0} />
      <div className="pharmacy-grid">
        {pharmacies.data?.map((p) => (
          <div key={p.id} className="card">
            <h3>{p.name}</h3>
            <p>
              {p.city}, {p.address}
            </p>
            <p className="muted">{p.openingHours}</p>
            <p className="muted">{p.phone}</p>
          </div>
        ))}
      </div>
    </section>
  )
}
