import { useAuth } from '../auth/useAuth'
import { LoyaltyCardPanel } from '../components/loyalty/LoyaltyCardPanel'

const roleNames = { Customer: 'Клієнт', Pharmacist: 'Фармацевт', Admin: 'Адміністратор' } as const

export function AccountPage() {
  const { user } = useAuth()
  if (!user) return null

  return (
    <div className="account-page">
      <section className="card account">
        <h1>Особистий кабінет</h1>
        <dl className="details">
          <dt>Ім'я</dt>
          <dd>{user.fullName}</dd>
          <dt>Email</dt>
          <dd>{user.email}</dd>
          <dt>Телефон</dt>
          <dd>{user.phone ?? '—'}</dd>
          <dt>Роль</dt>
          <dd>{roleNames[user.role]}</dd>
        </dl>
      </section>
      {user.role === 'Customer' && <LoyaltyCardPanel />}
    </div>
  )
}
