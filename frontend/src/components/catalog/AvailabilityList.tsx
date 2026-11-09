import type { PharmacyAvailability } from '../../api/types'
import { formatDistance } from '../../utils/format'

export function AvailabilityList({ items }: { items: PharmacyAvailability[] }) {
  return (
    <ul className="availability">
      {items.map(({ pharmacy, available }, index) => (
        <li key={pharmacy.id} className="availability__item">
          <div>
            <div className="availability__name">
              {pharmacy.name}
              {index === 0 && pharmacy.distanceKm !== null && <span className="badge badge--near">найближча</span>}
            </div>
            <div className="muted availability__address">
              {pharmacy.address} · {pharmacy.openingHours}
            </div>
          </div>
          <div className="availability__right">
            {pharmacy.distanceKm !== null && (
              <span className="availability__distance">{formatDistance(pharmacy.distanceKm)}</span>
            )}
            <span className="muted">{available} шт.</span>
          </div>
        </li>
      ))}
    </ul>
  )
}
