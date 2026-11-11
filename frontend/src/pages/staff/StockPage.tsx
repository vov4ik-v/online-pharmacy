import { staffApi } from '../../api/staff'
import { useApi } from '../../api/useApi'
import { StockManager } from '../../components/staff/StockManager'

export function StockPage() {
  const pharmacy = useApi((signal) => staffApi.myPharmacy(signal), 'my-pharmacy')

  return (
    <section className="staff">
      <div className="page-head">
        <div>
          <h1>Залишки аптеки</h1>
          {pharmacy.data && (
            <p className="muted">
              {pharmacy.data.name}, {pharmacy.data.address}
            </p>
          )}
        </div>
      </div>
      <StockManager scopeKey="mine" load={staffApi.stocks} save={staffApi.setStock} />
    </section>
  )
}
